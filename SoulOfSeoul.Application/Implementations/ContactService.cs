using Hangfire;
using Microsoft.Extensions.Logging;
using SoulOfSeoul.Application.DTOs.Contact;
using SoulOfSeoul.Application.Interfaces;
using SoulOfSeoul.Domain.Emuns;
using SoulOfSeoul.Domain.Entities;
using SoulOfSeoul.Domain.Interfaces;

namespace SoulOfSeoul.Application.Implementations;

public sealed class ContactService(
    IUnitOfWork unitOfWork,
    IBackgroundJobClient backgroundJobs,
    ILogger<ContactService> logger) : IContactService
{
    private const int PreviewLength = 100;
    private const int MaxReplyLength = 4000;

    public async Task<Result> CreateAsync(CreateContactDto dto, CancellationToken cancellationToken = default)
    {
        if (!Enum.IsDefined(dto.Subject) || dto.TextMessage.Trim().Length < 10)
            return Result.Failure("موضوع پیام معتبر نیست", ErrorType.Validation, ErrorCodes.Validation);
        var contactMessage = new Contact
        {
            SenderName = dto.Name.Trim(),
            SenderEmail = dto.Email.Trim().ToLowerInvariant(),
            Subject = dto.Subject,
            TextMessage = dto.TextMessage.Trim(),
        };
        await unitOfWork.ContactRepository.CreateAsync(contactMessage, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);

        return Result.Success();
    }



    public async Task<Result<PagedResult<ContactListItemDto>>> GetPagedAsync(ContactMessageStatus? status, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        if (status.HasValue && !Enum.IsDefined(status.Value))
            status = null;

        pageNumber = Math.Max(1, pageNumber);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var (items, total) = await unitOfWork.ContactRepository.GetPagedAsync(status, pageNumber, pageSize, cancellationToken);

        var dtos = items.Select(x => new ContactListItemDto(
            x.Id,
            x.SenderName,
            x.SenderEmail,
            x.Subject,
            Truncate(x.TextMessage, PreviewLength),
            x.CreateAt,
            x.Status)).ToList();

        var page = new PagedResult<ContactListItemDto>(dtos, total, pageNumber, pageSize);
        return Result<PagedResult<ContactListItemDto>>.Success(page);
    }
    private static string Truncate(string? text, int max)
    {
        if (string.IsNullOrEmpty(text)) return string.Empty;
        text = text.Trim();
        return text.Length <= max ? text : text[..max] + "…";
    }


    public async Task<Result<ContactDetailDto>> GetDetailAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var contact = await unitOfWork.ContactRepository.GetByReadOnlyAsync(id, cancellationToken);
        if (contact is null)
            return Result<ContactDetailDto>.Failure("پیغام مورد نظر یافت نشد", ErrorType.NotFound, ErrorCodes.NotFound);
        var status = contact.Status;
        if (status == ContactMessageStatus.New)
        {
            await unitOfWork.ContactRepository.MarkAsReadAsync(id, cancellationToken);
            status = ContactMessageStatus.Read;
        }
        var dto = new ContactDetailDto(contact.Id, contact.SenderName, contact.SenderEmail, contact.Subject, contact.TextMessage, contact.CreateAt,
         status, string.IsNullOrWhiteSpace(contact.AdminReply) ? null : contact.AdminReply, contact.ReplyAt);
        return Result<ContactDetailDto>.Success(dto);
    }


    public async Task<Result> ReplyAsync(ReplyContactDto dto, CancellationToken cancellationToken = default)
    {
        var reply = dto.Reply?.Trim();
        if (string.IsNullOrWhiteSpace(reply) || reply.Length > MaxReplyLength)
            return Result.Failure("متن پاسخ معتبر نیست", ErrorType.Validation, ErrorCodes.Validation);

        var contact = await unitOfWork.ContactRepository.GetByIdAsync(dto.Id, cancellationToken);

        if (contact?.Status == ContactMessageStatus.Replied)
            return Result.Failure("به این پیام قبلاً پاسخ داده شده است", ErrorType.Validation, ErrorCodes.Validation);

        if (contact is null)
            return Result.Failure("پیام مورد نظر پیدا نشد", ErrorType.NotFound, ErrorCodes.NotFound);

        contact.AdminReply = reply;
        contact.ReplyAt = DateTime.UtcNow;
        contact.Status = ContactMessageStatus.Replied;

        await unitOfWork.CompleteAsync(cancellationToken);
        try
        {
            backgroundJobs.Enqueue<IEmailSender>(sender => sender.SendAdminReplyEmailAsync(contact.SenderEmail, contact.SenderName,
           reply, contact.Subject.ToPersian(), CancellationToken.None));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Sending reply email failed for user {UserId}", contact.SenderEmail);
            return Result.Failure("ارسال ایمیل با خطا مواجه شد، لطفاً بعداً دوباره تلاش کنید.", ErrorType.Internal, ErrorCodes.EmailSendFailed);
        }


        return Result.Success();
    }


    public async Task<Result> DeleteAllRepliedAsync(CancellationToken cancellationToken)
    {
        var deletedCount = await unitOfWork.ContactRepository.DeleteAllRepliedAsync(cancellationToken);
        if (deletedCount == 0)
        {
            return Result.Failure("هیچ پیغام پاسخ داده شده ای برای حذف وجود ندارد", ErrorType.NotFound, ErrorCodes.NotFound);
        }

        return Result.Success();
    }
}