using Uni.Domain.Common;
using Uni.Domain.Enums;
using Uni.Domain.Errors;

namespace Uni.Domain.Entities;

public sealed class Enrollment
{
    private Enrollment() { }
    public Guid StudentId { get; private set; }
    public Guid SectionId { get; private set; }
    public EnrollmentState State { get; private set; }
    public decimal? Grade { get; private set; }
    public DateTime EnrolledAt { get; private set; }

    public static Result<Enrollment> Create(Guid studentId, Guid sectionId)
    {
        if (studentId == Guid.Empty)
            return EnrollmentErrors.InvalidStudent;

        if (sectionId == Guid.Empty)
            return EnrollmentErrors.InvalidSection;

        return new Enrollment
        {
            StudentId = studentId,
            SectionId = sectionId,
            State = EnrollmentState.Enrolled,
            Grade = null,
            EnrolledAt = DateTime.UtcNow
        };
    }

    public Result ChangeState(EnrollmentState newState)
    {
        if (!Enum.IsDefined(newState))
            return Result.Failure(EnrollmentErrors.InvalidState);

        if (State == EnrollmentState.Completed && newState == EnrollmentState.Dropped)
            return Result.Failure(EnrollmentErrors.CannotDropCompleted);

        if (State == EnrollmentState.Dropped && newState == EnrollmentState.Completed)
            return Result.Failure(EnrollmentErrors.CannotCompleteDropped);

        State = newState;
        return Result.Success();
    }

    public Result AssignGrade(decimal grade)
    {
        if (State == EnrollmentState.Dropped)
            return Result.Failure(EnrollmentErrors.CannotGradeDropped);

        if (grade < 0 || grade > 100)
            return Result.Failure(EnrollmentErrors.InvalidGrade);

        Grade = grade;
        return Result.Success();
    }
}