using LmsLinq;
using LmsLinq.Data;
using LmsLinq.Models;
using System.Text.RegularExpressions;
using static System.Collections.Specialized.BitVector32;

// Pure C# (.NET 10) in-memory LMS — practice LINQ against real-shaped data.
var db = LmsDb.CreateSeeded(seed: 42);



#region Q01

//var today = new DateTime(2026, 3, 15);


//var inactiveStudents = db.StudentList
//                       .Where(student => student.AdmissionDate.Year == 2025
//                       && (student.User.LastLoginAtUtc is null || (today - student.User.LastLoginAtUtc.Value).TotalDays >= 30))
//                       .OrderByDescending(student =>
//                                student.User.LastLoginAtUtc is null
//                                    ? double.MaxValue
//                                    : (today - student.User.LastLoginAtUtc.Value).TotalDays);


//#region Query Syntax

////var inactiveStudents =
////    from student in db.StudentList
////    where student.AdmissionDate.Year == 2025
////          && (student.User.LastLoginAtUtc == null ||
////              (today - student.User.LastLoginAtUtc.Value).TotalDays >= 30)
////    orderby (student.User.LastLoginAtUtc == null
////                ? double.MaxValue
////                : (today - student.User.LastLoginAtUtc.Value).TotalDays) descending
////    select student;

//#endregion

//Console.WriteLine($"\n===================== Q1 Answer =======================\n");
//foreach (var student in inactiveStudents)
//{
//    Console.WriteLine
//        ($"{student.StudentNumber}" +
//        $" {student.User.FirstName}" +
//        $" {student.User.LastName} "
//        + $"last login: {student.User.LastLoginAtUtc?.ToString("yyyy-MM-dd") ?? "never"}");
//}

#endregion

#region Q02

//var moduleLessons = db.CourseModuleList
//               .Where(module => module.Course.Code == "CS101")
//               .OrderBy(module => module.SortOrder)
//               .Take(1)
//               .Select(module => new
//               {
//                   LessonInfo = module.Lessons
//                   .OrderBy(lesson => lesson.SortOrder)
//                   .Select(lesson => new
//                   {
//                       LessonTitle = lesson.Title,
//                       LessonMinutes = lesson.EstimatedMinutes
//                   }),
//                   TotalTime = module.Lessons.Sum(lesson => lesson.EstimatedMinutes)
//               });

//#region Query Syntax

////var moduleLessons =
////    from module in db.CourseModuleList
////    where module.Course.Code == "CS101"
////    orderby module.SortOrder
////    select new
////    {
////        LessonInfo =
////            from lesson in module.Lessons
////            orderby lesson.SortOrder
////            select new
////            {
////                LessonTitle = lesson.Title,
////                LessonMinutes = lesson.EstimatedMinutes
////            },

////        TotalTime = module.Lessons.Sum(lesson => lesson.EstimatedMinutes)
////    };

////moduleLessons = moduleLessons.Take(1);
//#endregion

//foreach (var m in moduleLessons)
//{

//    foreach (var lesson in m.LessonInfo)
//    {
//        Console.WriteLine(
//            $"{lesson.LessonTitle}: {lesson.LessonMinutes} min");
//    }

//    Console.WriteLine($"Total module time: {m.TotalTime} min");
//}
#endregion

#region Q03

//var emptySections = db.SectionList
//                      .Where(section => section.Term.TermCode == "2026-SPRING"
//                      && !(section.Enrollments.Any(enroll => enroll.Student is not null)))
//                      .Select(s => new
//                      {
//                          s.SectionCode,
//                          CourseTitle = s.Course.Title,
//                          s.Capacity,

//                      });

//foreach (var section in emptySections)
//{
//    Console.WriteLine($"{section.SectionCode} {section.CourseTitle} (capacity {section.Capacity})");
//}
#endregion

#region Q04

//var oldestInstructors = db.InstructorList
//                          .Where(i => i.Department.Code == "SE")
//                          .OrderBy(i => i.HireDate)
//                          .Select(i => new
//                          {
//                              i.HireDate,
//                              FirstName = i.User.FirstName,
//                              LastName = i.User.LastName,
//                              i.AcademicTitle
//                          });

//foreach (var instructor in oldestInstructors)
//{
//    Console.WriteLine(
//        $"{instructor.HireDate.ToString("yyyy-MM-dd")}" +
//        $" {instructor.FirstName} {instructor.LastName}," +
//        $" {instructor.AcademicTitle}");
//}
#endregion

#region Q05

//var studentSchedule = db.StudentList
//                        .Where(student => student.StudentNumber == "S202500108")
//                        .SelectMany(student => student.Enrollments)
//                        .Where(enroll => enroll.EnrollmentStatus.Code == "ENROLLED")
//                        .Select(enroll => enroll.Section)
//                        .Where(section => section.Term.TermCode == "2026-SPRING")
//                        .SelectMany(section => section.MeetingSlots)
//                        .OrderBy(slots => slots.DayCode switch
//                        {
//                            'S' => 0,
//                            'M' => 1,
//                            'T' => 2,
//                            'W' => 3,
//                            'H' => 4,
//                            'F' => 5,
//                            _ => 6
//                        })
//                        .ThenBy(slots => slots.StartTime)
//                        .Select(slots => new
//                        {
//                            slots.DayCode,
//                            slots.StartTime,
//                            slots.EndTime,
//                            SectionCode = slots.Section.SectionCode.Split('-')[0],
//                            Class = slots.Section.Course.Title,
//                            Room = slots.Section.Location
//                        });

//foreach (var slot in studentSchedule)
//{
//    Console.WriteLine(
//       $"{slot.DayCode} {slot.StartTime:hh\\:mm}-{slot.EndTime:hh\\:mm}  " +
//       $"{slot.SectionCode} {slot.Class}  @ {slot.Room}"
//   );
//}
#endregion

#region Q06

//var InstructorSection = db.InstructorList
//                          .Where(ins => ins.EmployeeNumber == "EMP-2015-1000")
//                          .SelectMany(ins => ins.SectionAssignments)
//                          .Select(InstructorSection => InstructorSection.Section)
//                          .Where(section => section.Term.TermCode == "2026-SPRING")
//                          .Select(section => new
//                          {
//                              section.SectionCode,
//                              EnrolledWithCapacity =
//                              $"{section.Enrollments.Count(enroll => enroll.EnrollmentStatus.Code == "ENROLLED")}/{section.Capacity}",
//                              Fill =
//                              section.Enrollments.Count(enroll => enroll.EnrollmentStatus.Code == "ENROLLED") * 100 / section.Capacity,
//                              Waitlist = section.Enrollments.Count(enroll => enroll.EnrollmentStatus.Code == "WAITLIST")

//                          })
//                          .OrderByDescending(section => section.Fill);

//foreach(var section in InstructorSection)
//{
//    Console.WriteLine($"{section.SectionCode} {section.EnrolledWithCapacity} ({section.Fill}%) waitlist {section.Waitlist}");
//}

#endregion

#region Q07
//var bestPaymentMethods = db.PaymentMethodList
//                     .Select(method => new
//                     {
//                         method.Name,
//                         Total = method.Payments.Sum(payment => payment.Amount),
//                         LargestPayment = method.Payments
//                                                .Select(payment => payment.Amount)
//                                                .DefaultIfEmpty(0)
//                                                .Max()
//                     })
//                     .OrderByDescending(method => method.Total);


//foreach (var method in bestPaymentMethods)
//{
//    Console.WriteLine($"{method.Name}   {method.Total:N0} EGP  largest {method.LargestPayment:N0}");
//}
#endregion

#region Q08

//var freeInstructors = db.InstructorList
//                        .Where(ins => !(ins.SectionAssignments.Any(section => section.Section.Term.TermCode == "2026-SPRING")))
//                        .Select(ins => new
//                        {
//                            Department = ins.Department.Code,
//                            FirstName = ins.User.FirstName,
//                            LastName = ins.User.LastName,
//                            Title = ins.AcademicTitle
//                        });


//foreach (var instructor in freeInstructors)
//{
//    Console.WriteLine($"{instructor.Department} {instructor.FirstName} {instructor.LastName} ({instructor.Title})");
//}

#endregion

#region Q09

//var courseResults = db.CourseList
//                   .Where(course => course.Title.Contains("Data"))
//                   .Select(course => new
//                   {
//                       Code = course.Code,
//                       Name = course.Title
//                   });

//var programResults = db.ProgramList
//                       .Where(program => program.Name.Contains("Data"))
//                       .Select(program => new
//                       {
//                           Code = program.Code,
//                           Name = program.Name
//                       });

//var departmentResults = db.DepartmentList
//                          .Where(department => department.Name.Contains("Data"))
//                          .Select(department => new
//                          {
//                              Code = department.Code,
//                              Name = department.Name
//                          });

//var allResults = courseResults
//    .Concat(programResults)
//    .Concat(departmentResults);

//Console.WriteLine($"{allResults.Count()} Results; Courses tab: ");
//foreach (var course in courseResults)
//{
//    Console.WriteLine($"{course.Code} {course.Name}");
//}



#endregion

#region Q10

//var freeSections = db.SectionList
//                     .Where(section => section.Term.TermCode == "2026-SPRING"
//                     && section.Enrollments.Count(enroll => enroll.EnrollmentStatus.Code == "ENROLLED") < section.Capacity)
//                     .Select(section => new
//                     {
//                         SectionCode = section.SectionCode,

//                         NextStudent = section.Enrollments
//                                              .Where(enroll => enroll.EnrollmentStatus.Code == "WAITLIST")
//                                              .OrderBy(enroll => enroll.WaitlistPosition)
//                                              .Select(enroll => new
//                                              {
//                                                  StudentNumber = enroll.Student.StudentNumber,
//                                                  enroll.WaitlistPosition
//                                              })
//                                              .FirstOrDefault()
//                     });


//foreach (var section in freeSections)
//{
//    if (section.NextStudent is not null)
//        Console.WriteLine($"{section.SectionCode}: promote {section.NextStudent.StudentNumber} (waitlist #{section.NextStudent.WaitlistPosition})");
//    else
//        Console.WriteLine($"{section.SectionCode}: No students on waitlist");
//}


#endregion

#region Q11

//int page = 2, size = 10;

//var rosterPage = db.SectionList
//                   .Where(section => section.SectionCode == "CS101-T6-S1")
//                   .SelectMany(section => section.Enrollments)
//                   .Where(enroll => enroll.EnrollmentStatus.Code == "ENROLLED")
//                   .Select(enroll => enroll.Student)
//                   .Select(student => new
//                   {
//                       LastName = student.User.LastName,
//                       FirstName = student.User.FirstName,
//                   })
//                   .OrderBy(student => student.LastName).ThenBy(student => student.FirstName)
//                   .Skip((page - 1) * size)
//                   .Take(size);


//Console.WriteLine(string.Join(" | ",
//    rosterPage.Select(student => $"{student.LastName}, {student.FirstName}")));

#endregion

#region Q12

//var invoice = db.InvoiceItemList
//                .Where(inv => inv.Invoice.InvoiceNumber == "INV-2026-SPRING-S202100014")
//                .Select(item => new
//                {
//                    item.Description,
//                    item.UnitPrice,
//                    Total = item.Invoice.TotalAmount,
//                    Paid = item.Invoice.PaidAmount,
//                    Remaining = item.Invoice.TotalAmount - item.Invoice.PaidAmount,                           
//                });

//foreach (var item in invoice)
//{
//    Console.WriteLine($"{item.Description}                  {item.UnitPrice}");
//}

//var firstItem = invoice.FirstOrDefault();

//if (firstItem != null)
//{
//    Console.WriteLine(
//        $"Total {firstItem.Total}  Paid {firstItem.Paid}  Remaining {firstItem.Remaining}");
//}


#endregion

#region Q13

//var unpaidVoice = db.InvoiceList
//                    .Where(inv => inv.TotalAmount > inv.PaidAmount)
//                    .Select(inv => inv.Student.User.Email)
//                    .Distinct()
//                    .Chunk(100);

//foreach (var batch in unpaidVoice)
//{
//    Console.WriteLine($"Batch of {batch.Length}: {string.Join(" .. ", batch)}");
//}

#endregion

#region Q14

//var student = db.StudentList
//    .Where(stud => stud.StudentNumber == "S202400059")
//    .Select(stud => new
//    {
//        Student = stud,

//        Program = stud.Memberships
//            .Select(member => member.Program)
//            .FirstOrDefault(),

//        PassedCourses = stud.Memberships
//            .SelectMany(member => member.Enrollments)
//            .Where(enroll => enroll.FinalScore > 60)
//    })
//    .FirstOrDefault();

//    var passedCount = student?.PassedCourses
//        .Select(enroll => enroll.Section.CourseId)
//        .Distinct()
//        .Count();

//    var coursesToApply = student?.Program?.ProgramCourses
//        .Select(prog => prog.Course)
//        .Where(course => !student.PassedCourses
//            .Any(enroll => enroll.Section.CourseId == course.Id))
//        .Where(course => course.Prerequisites.All(prereq =>
//            student.PassedCourses.Any(enroll =>
//                enroll.Section.CourseId == prereq.PrerequisiteCourseId &&
//                enroll.FinalScore >= prereq.MinimumGradePercent)))
//        .Select(course => course.Code);

//    Console.WriteLine($"{student?.Program?.Code}, passed {passedCount} courses");
//    Console.WriteLine(string.Join(", ", coursesToApply));




#endregion

#region Q15

//var student = db.EnrollmentList
//                .Where(e => e.Student.CurrentGpa is < 2.0m
//                && e.Section.Term.TermCode == "2026-SPRING")
//                .SelectMany(e => e.AttendanceRecords)
//                .Where(ar => ar.AttendanceStatus.Code == "ABSENT")
//                .Select(ar => ar.Enrollment)
//                .Select(enroll => new
//                {
//                    StudentNumber = enroll.Student.StudentNumber,
//                    CurrentGPA = enroll.Student.CurrentGpa,
//                    CourseCode = enroll.Section.Course.Code,
//                });

//foreach (var s in student)
//{
//    Console.WriteLine($"{s.StudentNumber} {s.CurrentGPA} {s.CourseCode}");
//}


#endregion

#region Q16

//var enrollments = db.EnrollmentList
//                    .Where(enroll => enroll.Section.Term.TermCode == "2025-SPRING" &&
//                    enroll.AttendanceRecords.All(ar => ar.AttendanceStatus.Code == "PRESENT" && ar.MinutesLate == 0)
//                    && enroll.AttendanceRecords.Any())
//                    .Select(enroll => new
//                    {
//                        StudentNumber = enroll.Student.StudentNumber,
//                        CourseCode = enroll.Section.Course.Code,
//                        SessionCount = enroll.AttendanceRecords.Count
//                    });

//foreach (var enroll in enrollments)
//{
//    Console.WriteLine($"{enroll.StudentNumber} {enroll.CourseCode} ({enroll.SessionCount} sessions)");
//}


#endregion

#region Q17

//var riskyStudent = db.StudentList
//                     .Where(stud => stud.CurrentGpa < 2.0m
//                     && stud.Enrollments.Any(e => e.EnrollmentStatus.Code == "ENROLLED")
//                     && stud.Invoices.Any(i => i.TotalAmount > i.PaidAmount))
//                     .Select(stud => new
//                     {
//                         stud.StudentNumber,
//                         stud.CurrentGpa,
//                         MoneyOwed = stud.Invoices
//                                    .Where(i => i.TotalAmount > i.PaidAmount)
//                                    .Sum(i => i.TotalAmount - i.PaidAmount)

//                     })
//                      .OrderBy(s => s.CurrentGpa)
//                      .ThenByDescending(s => s.MoneyOwed);

//foreach (var stud in riskyStudent)
//{
//    Console.WriteLine($"{stud.StudentNumber} GPA {stud.CurrentGpa} owes {stud.MoneyOwed}");
//}

#endregion

#region Q18

//var hardestCourses = db.CourseList
//                       .Select(c => new
//                       {
//                           c.Code,
//                           FinalScores = c.Sections
//                                          .Where(s => s.Term.TermCode == "2025-SPRING")
//                                          .SelectMany(s => s.Enrollments)
//                                          .Where(e => e.FinalScore.HasValue)
//                                          .Select(e => e.FinalScore!.Value)
//                       })
//                       .Where(c => c.FinalScores.Any())
//                       .Select(c => new
//                       {
//                           c.Code,
//                           Average = c.FinalScores.Average(),
//                           Lowest = c.FinalScores.Min(),
//                           Highest = c.FinalScores.Max()
//                       })
//                       .OrderBy(c => c.Average)
//                       .Take(5);


//foreach (var course in hardestCourses)
//{
//    Console.WriteLine($"{course.Code} avg {course.Average:F2} min {course.Lowest} max {course.Highest}");
//}

#endregion

#region Q19

//var studentEnrollments = db.StudentList
//    .Where(s => s.StudentNumber == "S202300178")
//    .SelectMany(s => s.Enrollments);


//var studentTranscript = studentEnrollments
//    .Where(e => e.FinalGrade != null)
//    .OrderBy(e => e.Section.Term.TermCode)
//    .ThenBy(e => e.Section.Course.Code)
//    .Select(e => new
//    {
//        TermCode = e.Section.Term.TermCode,
//        CourseCode = e.Section.Course.Code,
//        FinalGrade = e.FinalGrade,

//        CreditHours = e.FinalScore.HasValue &&
//                      e.FinalScore.Value >= e.Section.Course.PassingScore
//            ? e.Section.Course.CreditHours
//            : 0
//    });

//var lastTerm = studentEnrollments
//    .Select(e => e.Section.Term.TermCode)
//    .Where(term => term != null)
//    .OrderByDescending(term => term)
//    .FirstOrDefault() ?? "No terms found";


//foreach (var course in studentTranscript)
//{
//    Console.WriteLine(
//        $"{course.TermCode}  {course.CourseCode}  " +
//        $"{course.FinalGrade}  {course.CreditHours}h");
//}

//Console.WriteLine($"Last term studied: {lastTerm}");
#endregion

#region Q20

var fullCourses = db.CourseList
                    .Select(c => new
                    {
                        c.Code,
                        CountOfSections = c.Sections
                                           .Count(s => s.Term.TermCode == "2026-SPRING" && s.Capacity > 0
                                           && s.Enrollments.Any(e => e.EnrollmentStatus.Code == "WAITLIST")
                                           && s.Enrollments.Count(e => e.EnrollmentStatus.Code == "ENROLLED") * 100.0 / s.Capacity >= 80)

                    })
                     .Where(c => c.CountOfSections > 0)
                     .OrderByDescending(c => c.CountOfSections);

foreach (var course in fullCourses)
{
    Console.WriteLine($"{course.Code}: {course.CountOfSections} sections");
}
#endregion
