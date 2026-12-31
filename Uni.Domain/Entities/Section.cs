using Uni.Domain.Common;
using Uni.Domain.Enums;
using Uni.Domain.Errors;

namespace Uni.Domain.Entities;

public sealed class Section : BaseEntity
{
    private Section() { }
    public const int MaxCapacity = 10;

    public int SectionNum { get; private set; }
    public int Capacity { get; private set; } = MaxCapacity;
    public TimeOnly StartTime { get; private set; }
    public TimeOnly EndTime { get; private set; }
    public SectionDays Days { get; private set; }
    public Guid CourseId { get; private set; }
    public Guid InstructorId { get; private set; }

    public static Result<Section> Create(
        int sectionNum,
        TimeOnly startTime,
        TimeOnly endTime,
        SectionDays days,
        Guid courseId,
        Guid instructorId)
    {
        if (sectionNum <= 0)
            return SectionErrors.InvalidSectionNumber;

        if (endTime <= startTime)
            return SectionErrors.InvalidTimeRange;

        if (!Enum.IsDefined(days))
            return SectionErrors.InvalidDays;
        
        if (courseId == Guid.Empty)
            return SectionErrors.InvalidCourse;

        if (instructorId == Guid.Empty)
            return SectionErrors.InvalidInstructor;

        return new Section
        {
            SectionNum = sectionNum,
            Capacity = MaxCapacity,
            StartTime = startTime,
            EndTime = endTime,
            Days = days,
            CourseId = courseId,
            InstructorId = instructorId
        };
    }

    public bool HasTimeConflictWith(Section other) =>
        Days == other.Days && StartTime < other.EndTime && other.StartTime < EndTime;

    public bool IsFull(int currentEnrolledCount) => currentEnrolledCount >= Capacity;
}