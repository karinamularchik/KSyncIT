using KSyncIT.Models;
using System;
using System.Linq;

namespace KSyncIT.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
          //  context.Database.EnsureCreated();

            // --- 1. КУРСЫ ---
            if (!context.Courses.Any())
            {
                context.Courses.AddRange(new Course[] {
                    new Course { Title = "C# Программирование", Price = 12000, Description = "Разработка игр на Unity и приложений" },
                    new Course { Title = "Python для детей", Price = 10000, Description = "Основы логики и создание ботов" },
                    new Course { Title = "UI/UX Дизайн", Price = 15000, Description = "Проектирование интерфейсов в Figma" }
                });
                context.SaveChanges();
            }

            // --- 2. ПЕДАГОГИ (С датами рождения!) ---
            if (!context.Teachers.Any())
            {
                context.Teachers.AddRange(new Teacher[] {
                    new Teacher { FullName = "Иванов Иван И.", Email = "teacher1@ksync.it", Specialization = "C# / .NET", WeeklyLoad = 24, BirthDate = new DateTime(1995, 5, 15) },
                    new Teacher { FullName = "Петрова Анна С.", Email = "teacher2@ksync.it", Specialization = "Python / ML", WeeklyLoad = 18, BirthDate = new DateTime(1998, 11, 20) }
                });
                context.SaveChanges();
            }

            // --- 3. ЗАРПЛАТНЫЕ СТАВКИ (Чтобы зарплата считалась!) ---
            if (!context.TeacherRates.Any())
            {
                var t1 = context.Teachers.First();
                context.TeacherRates.AddRange(new TeacherRate[] {
                    new TeacherRate { TeacherId = t1.Id, Name = "Групповой стандарт", LessonType = "Групповой", DurationMinutes = 120, Amount = 36, MinResidents = 0 },
                    new TeacherRate { TeacherId = t1.Id, Name = "Групповой 7+", LessonType = "Групповой", DurationMinutes = 120, Amount = 40, MinResidents = 7 },
                    new TeacherRate { TeacherId = t1.Id, Name = "Отработка", LessonType = "Отработка", DurationMinutes = 60, Amount = 18 },
                    new TeacherRate { TeacherId = t1.Id, Name = "Пробник", LessonType = "Пробник", DurationMinutes = 60, Amount = 20 }
                });
                context.SaveChanges();
            }

            // --- 4. УЧЕБНЫЕ ГРУППЫ ---
            if (!context.StudyGroups.Any())
            {
                var course = context.Courses.First();
                var teacher = context.Teachers.First();

                context.StudyGroups.Add(new StudyGroup
                {
                    Name = "C# Вечер (Пн/Ср)",
                    CourseId = course.Id,
                    TeacherId = teacher.Id,
                    MaxCapacity = 12
                });
                context.SaveChanges();
            }

            // --- 5. РЕЗИДЕНТЫ (С данными для договора!) ---
            if (!context.Residents.Any())
            {
                var group = context.StudyGroups.First();
                context.Residents.AddRange(new Resident[] {
                    new Resident {
                        FullName = "Смирнов Артём П.", Phone = "+375291112233", ContractNumber = "КС-2024-01",
                        Balance = 500, StudyGroupId = group.Id, ParentName = "Смирнова Ольга Викторовна",
                        Address = "г. Минск, ул. Ленина 15-40", Location = "ТЦ \"Арена Сити\"",
                        BirthDate = new DateTime(2012, 3, 10), Gender = "Мужчина",
                        PassportSeries = "MP3344556", PassportIssuedBy = "Центральное РУВД", RegistrationAddress = "г. Минск, ул. Ленина 15-40"
                    }
                });
                context.SaveChanges();
            }

            // --- 6. ПОЛЬЗОВАТЕЛИ (С правильными связями!) ---
            if (!context.Users.Any())
            {
                var teacher = context.Teachers.First();
                var resident = context.Residents.First();

                context.Users.AddRange(new User[] {
                    new User { Email = "admin@ksync.it", Password = "123", Role = "Manager" },
                    new User { Email = "teacher1@ksync.it", Password = "123", Role = "Teacher", TeacherId = teacher.Id },
                    new User { Email = "parent1@ksync.it", Password = "123", Role = "Parent", ResidentId = resident.Id }
                });
                context.SaveChanges();
            }

            // --- 7. УРОКИ И ПОСЕЩАЕМОСТЬ (Чтобы виджет и зарплата не были пустыми) ---
            if (!context.Lessons.Any())
            {
                var group = context.StudyGroups.First();
                var resident = context.Residents.First();
                var teacher = context.Teachers.First();

                // Прошлый урок (проведенный)
                var oldLesson = new Lesson
                {
                    StartTime = DateTime.Now.AddDays(-2),
                    BranchName = "ТЦ \"Арена Сити\"",
                    LessonType = "Групповой",
                    StudyGroupId = group.Id,
                    TeacherId = teacher.Id
                };
                context.Lessons.Add(oldLesson);
                context.SaveChanges();

                // Отметка, что ребенок был (для галочки в виджете и + к зарплате)
                context.Attendances.Add(new Attendance
                {
                    LessonId = oldLesson.Id,
                    ResidentId = resident.Id,
                    IsPresent = true,
                    PriceAtMoment = 500
                });

                // Будущий урок (для синих часиков в виджете)
                context.Lessons.Add(new Lesson
                {
                    StartTime = DateTime.Now.AddDays(-2),
                    BranchName = "Неманская", 
                    LessonType = "Групповой",
                    StudyGroupId = group.Id,
                    TeacherId = teacher.Id
                });

                context.SaveChanges();
            }

            // --- 8. ЗАДАЧИ ---
            if (!context.StaffTasks.Any())
            {
                context.StaffTasks.AddRange(new StaffTask[] {
                    new StaffTask { Title = "Позвонить Смирновым", Description = "Уточнить дату оплаты", Status = "На сегодня", ExecutorName = "Иванов И.И." },
                    new StaffTask { Title = "Подготовить договор", Description = "Новый ученик на Python", Status = "На завтра", ExecutorName = "Администратор" }
                });
                context.SaveChanges();
            }
        }
    }
}