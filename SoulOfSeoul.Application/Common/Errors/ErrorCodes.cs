namespace SoulOfSeoul.Application.Common.Errors
{
    public static class ErrorCodes
    {
        public const string Validation = "Validation";
        public const string NotFound = "NotFound";
        public const string Conflict = "Conflict";
        public const string Unexpected = "Unexpected";
        public const string Unauthorized = "Unauthorized";
        public const string Forbidden = "Forbidden";
        public const string BadRequest = "BadRequest";
        public const string InternalError = "InternalError";
        public const string ServiceUnavailable = "ServiceUnavailable";
        public const string Concurrency = "Concurrency";

        public const string InvalidCredentials = "InvalidCredentials";
        public const string UserNotFound = "UserNotFound";
        public const string UserAlreadyExists = "UserAlreadyExists";
        public const string UsernameTaken = "UsernameTaken";
        public const string EmailTaken = "EmailTaken";
        public const string PhoneTaken = "PhoneTaken";
        public const string EmailNotVerified = "EmailNotVerified";
        public const string AccountInactive = "AccountInactive";
        public const string AccountLocked = "AccountLocked";
        public const string PasswordMismatch = "PasswordMismatch";
        public const string WeakPassword = "WeakPassword";
        public const string PasswordSameAsOld = "PasswordSameAsOld";

        public const string TokenInvalid = "TokenInvalid";
        public const string TokenExpired = "TokenExpired";
        public const string TokenRevoked = "TokenRevoked";
        public const string RefreshTokenInvalid = "RefreshTokenInvalid";

        public const string ArtistNotFound = "ArtistNotFound";
        public const string ArtistSlugTaken = "ArtistSlugTaken";
        public const string AlbumNotFound = "AlbumNotFound";
        public const string AlbumSlugTaken = "AlbumSlugTaken";
        public const string TrackNotFound = "TrackNotFound";
        public const string TrackSlugTaken = "TrackSlugTaken";
        public const string TrackNumberTaken = "TrackNumberTaken";
        public const string InvalidAudioFile = "InvalidAudioFile";
        public const string FileTooLarge = "FileTooLarge";

        public const string StoryNotFound = "StoryNotFound";
        public const string StoryExpired = "StoryExpired";
        public const string InvalidMediaFile = "InvalidMediaFile";

        public const string ContactNotFound = "ContactNotFound";
        public const string ContactAlreadyReplied = "ContactAlreadyReplied";
        public const string TooManyRequests = "TooManyRequests";

        public const string EmailSendFailed = "EmailSendFailed";
        public const string EmailMaxAttemptsReached = "EmailMaxAttemptsReached";

        public const string FileUploadFailed = "FileUploadFailed";
        public const string FileNotFound = "FileNotFound";
    }
}
