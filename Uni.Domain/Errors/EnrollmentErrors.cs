using Uni.Domain.Common;

namespace Uni.Domain.Errors;

public static class EnrollmentErrors
{
    public static readonly Error NotFound =
        Error.NotFound("Enrollment.NotFound", "The specified enrollment record was not found.");

    public static readonly Error AlreadyEnrolled =
        Error.Conflict("Enrollment.AlreadyEnrolled", "The student is already enrolled in this section.");

    public static readonly Error UserNotStudent =
        Error.Validation("Enrollment.UserNotStudent", "Only students can enroll in sections.");

    public static readonly Error InvalidGrade =
        Error.Validation("Enrollment.InvalidGrade", "Grade must be between 0 and 100.");

    public static readonly Error CannotDropCompleted =
        Error.Conflict("Enrollment.CannotDropCompleted", "Cannot drop a course that has already been completed.");

    public static readonly Error InvalidStudent =
    Error.Validation("Enrollment.InvalidStudent", "A valid student must be specified.");

    public static readonly Error InvalidSection =
        Error.Validation("Enrollment.InvalidSection", "A valid section must be specified.");

    public static readonly Error InvalidState =
        Error.Validation("Enrollment.InvalidState", "The specified enrollment state is invalid.");

    public static readonly Error CannotCompleteDropped =
        Error.Conflict("Enrollment.CannotCompleteDropped", "Cannot mark a dropped enrollment as completed.");

    public static readonly Error CannotGradeDropped =
        Error.Conflict("Enrollment.CannotGradeDropped", "Cannot assign a grade to a dropped enrollment.");
}