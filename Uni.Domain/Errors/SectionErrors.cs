using Uni.Domain.Common;

namespace Uni.Domain.Errors;

public static class SectionErrors
{
    public static readonly Error NotFound =
        Error.NotFound("Section.NotFound", "The specified section was not found.");

    public static readonly Error InvalidSectionNumber =
        Error.Validation("Section.InvalidSectionNumber", "Section number must be greater than zero.");

    public static readonly Error InvalidTimeRange =
        Error.Validation("Section.InvalidTimeRange", "End time must be after start time.");

    public static readonly Error DuplicateSectionNumber =
        Error.Conflict("Section.DuplicateSectionNumber", "A section with this number already exists for this course.");

    public static readonly Error Full =
        Error.Conflict("Section.Full", "This section has reached its maximum capacity of 10 students.");

    public static readonly Error InstructorNotFound =
        Error.NotFound("Section.InstructorNotFound", "The specified instructor was not found.");

    public static readonly Error UserNotInstructor =
        Error.Validation("Section.UserNotInstructor", "The assigned user must be an instructor.");

    public static readonly Error TimeConflict =
        Error.Conflict("Section.TimeConflict", "This section conflicts with another section in the schedule.");

    public static readonly Error HasEnrolledStudents =
        Error.Conflict("Section.HasEnrolledStudents", "Cannot delete a section that has enrolled students.");

    public static readonly Error InvalidDays =
    Error.Validation("Section.InvalidDays", "Section days must be SunMon or TueWed.");

    public static readonly Error InvalidCourse =
        Error.Validation("Section.InvalidCourse", "A valid course must be specified.");

    public static readonly Error InvalidInstructor =
        Error.Validation("Section.InvalidInstructor", "A valid instructor must be specified.");
}