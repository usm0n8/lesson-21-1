// 1
using Infrastructure.Service;

StatisticsService statisticsService = new StatisticsService();
// System.Console.WriteLine(statisticsService.GetTotalStudentsCount());

// 2
// System.Console.WriteLine(statisticsService.GetTotalGroupsCount());

// 3
// System.Console.WriteLine(statisticsService.GetTotalCoursesCount());

// 4
// System.Console.WriteLine(statisticsService.GetTotalMentorsCount());

// 5
// var a = statisticsService.GetAllStartDates();
// foreach (var item in a)
// {
//     System.Console.WriteLine(item);
// }

// 6
StudentService studentService = new StudentService();
// var a = studentService.GetStudentsWithGroups();
// foreach (var item in a)
// {
//     System.Console.WriteLine(item);
// }

// 7
// var a = studentService.GetStudentsWithoutGroups();
// foreach (var item in a)
// {
//     System.Console.WriteLine(item);
// }

// 8
// var a = studentService.GetDroppedOutStudents();
// foreach (var item in a)
// {
//     System.Console.WriteLine(item);
// }

// 9
// var a = studentService.GetGraduatedStudents();
// foreach (var item in a)
// {
//     System.Console.WriteLine(item);
// }

// 10
GroupService groupService = new GroupService();
// var a = groupService.GetStudentsPerGroup();
// foreach (var item in a)
// {
//     System.Console.WriteLine(item);
// }

// 11
// var a = groupService.GetEmptyGroups();
// foreach (var item in a)
// {
//     System.Console.WriteLine(item);
// }

// 12
CourseService courseService = new CourseService();
// var a = courseService.GetStudentsPerCourse();
// foreach (var item in a)
// {
//     System.Console.WriteLine(item);
// }

// 13
// System.Console.WriteLine(courseService.GetMostPopularCourse());

// 14
// var a = courseService.GetLeastPopularCourses();
// foreach (var item in a)
// {
//     System.Console.WriteLine(item);
// }

// 15
// var a = courseService.GetTopThreeCourses();
// foreach (var item in a)
// {
//     System.Console.WriteLine(item);
// }

// 16
MentorService mentorService = new MentorService();
// System.Console.WriteLine(mentorService.GetMentorWithMostStudents());

// 17
var a = mentorService.GetMentorsWithMultipleCourses();
foreach (var item in a)
{
    System.Console.WriteLine(item);
}