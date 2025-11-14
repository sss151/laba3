using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace StudentManagement
{
    // Классы для хранения данных
    public class Institute
    {
        public string Name { get; set; }
        public List<Course> Courses { get; set; }
        public List<Student> Students { get; set; }

        public Institute()
        {
            Courses = new List<Course>();
            Students = new List<Student>();
        }
    }

    public class Course
    {
        public int Number { get; set; }
        public List<Group> Groups { get; set; }

        public Course()
        {
            Groups = new List<Group>();
        }
    }

    public class Group
    {
        public string Name { get; set; }
        public List<Student> Students { get; set; }

        public Group()
        {
            Students = new List<Student>();
        }
    }

    public class Student
    {
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public List<int> Grades { get; set; }

        public Student()
        {
            Grades = new List<int>();
        }

        public double AverageGrade => Grades.Count > 0 ? Grades.Average() : 0;
        public int TwosCount => Grades.Count(g => g == 2);
    }

    public class Subject
    {
        public string Name { get; set; }
        public List<string> Departments { get; set; }

        public Subject()
        {
            Departments = new List<string>();
        }
    }

    class Program
    {
        private static List<Institute> institutes = new List<Institute>();
        private static List<Subject> subjects = new List<Subject>();

        static void Main(string[] args)
        {
            LoadDataFromFile("students.txt");

            while (true)
            {
                Console.WriteLine("=== СИСТЕМА УПРАВЛЕНИЯ СТУДЕНТАМИ ===");
                Console.WriteLine("1. Вывести всех студентов");
                Console.WriteLine("2. Найти студентов с 2+ двойками и удалить их");
                Console.WriteLine("3. Добавить нового студента");
                Console.WriteLine("4. Показать институты и курсы");
                Console.WriteLine("5. Показать предметы");
                Console.WriteLine("6. Сохранить данные в файл");
                Console.WriteLine("7. Выход");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        DisplayAllStudents();
                        break;
                    case "2":
                        FindAndRemoveStudentsWithTwoOrMoreTwos();
                        break;
                    case "3":
                        AddNewStudent();
                        break;
                    case "4":
                        DisplayInstitutesAndCourses();
                        break;
                    case "5":
                        DisplaySubjects();
                        break;
                    case "6":
                        SaveDataToFile("students.txt");
                        break;
                    case "7":
                        SaveDataToFile("students.txt");
                        Console.WriteLine("Данные сохранены. Выход из программы.");
                        return;
                    default:
                        Console.WriteLine("Неверный выбор!");
                        break;
                }

                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
                Console.Clear();
            }
        }

        // Загрузка данных из файла
        static void LoadDataFromFile(string filename)
        {
            if (!File.Exists(filename))
            {
                Console.WriteLine($"Файл {filename} не найден. Будет создан новый файл при сохранении.");
                return;
            }

            try
            {
                institutes.Clear();
                using (StreamReader sr = new StreamReader(filename))
                {
                    string line;
                    while ((line = sr.ReadLine()) != null)
                    {
                        if (string.IsNullOrWhiteSpace(line)) continue;

                        string[] parts = line.Split(';');
                        if (parts.Length >= 6)
                        {
                            string lastName = parts[0];
                            string firstName = parts[1];
                            string instituteName = parts[2];
                            int courseNumber = int.Parse(parts[3]);
                            string groupName = parts[4];

                            // Создаем студента
                            Student student = new Student
                            {
                                LastName = lastName,
                                FirstName = firstName
                            };

                            // Обработка оценок
                            string[] gradeStrings = parts[5].Split(',');
                            foreach (string gradeStr in gradeStrings)
                            {
                                if (int.TryParse(gradeStr, out int grade))
                                {
                                    student.Grades.Add(grade);
                                }
                            }

                            // Находим или создаем институт
                            var institute = institutes.FirstOrDefault(i => i.Name == instituteName);
                            if (institute == null)
                            {
                                institute = new Institute { Name = instituteName };
                                institutes.Add(institute);
                            }

                            // Находим или создаем курс
                            var course = institute.Courses.FirstOrDefault(c => c.Number == courseNumber);
                            if (course == null)
                            {
                                course = new Course { Number = courseNumber };
                                institute.Courses.Add(course);
                            }

                            // Находим или создаем группу
                            var group = course.Groups.FirstOrDefault(g => g.Name == groupName);
                            if (group == null)
                            {
                                group = new Group { Name = groupName };
                                course.Groups.Add(group);
                            }

                            // Добавляем студента в группу и институт
                            group.Students.Add(student);
                            institute.Students.Add(student);
                        }
                    }
                }
                Console.WriteLine($"Данные загружены из файла {filename}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке файла: {ex.Message}");
            }
        }

        // Сохранение данных в файл
        static void SaveDataToFile(string filename)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(filename, false, System.Text.Encoding.UTF8))
                {
                    foreach (var institute in institutes)
                    {
                        foreach (var course in institute.Courses)
                        {
                            foreach (var group in course.Groups)
                            {
                                foreach (var student in group.Students)
                                {
                                    string grades = string.Join(",", student.Grades);
                                    sw.WriteLine($"{student.LastName};{student.FirstName};{institute.Name};{course.Number};{group.Name};{grades}");
                                }
                            }
                        }
                    }
                }
                Console.WriteLine($"Данные сохранены в файл {filename}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при сохранении файла: {ex.Message}");
            }
        }

        // Вывод всех студентов
        static void DisplayAllStudents()
        {
            var allStudents = institutes.SelectMany(i => i.Students).ToList();

            if (allStudents.Count == 0)
            {
                Console.WriteLine("Список студентов пуст.");
                return;
            }

            Console.WriteLine("СПИСОК ВСЕХ СТУДЕНТОВ:");
            Console.WriteLine("==================================================================================");
            Console.WriteLine("| Фамилия | Имя | Институт | Курс | Группа | Оценки | Ср. балл |");
            Console.WriteLine("==================================================================================");

            foreach (var institute in institutes)
            {
                foreach (var course in institute.Courses)
                {
                    foreach (var group in course.Groups)
                    {
                        foreach (var student in group.Students)
                        {
                            string grades = string.Join(", ", student.Grades);
                            // Находим институт, курс и группу студента
                            var studentInstitute = institutes.First(i => i.Students.Contains(student));
                            var studentCourse = studentInstitute.Courses.First(c => c.Groups.Any(g => g.Students.Contains(student)));
                            var studentGroup = studentCourse.Groups.First(g => g.Students.Contains(student));

                            Console.WriteLine($"| {student.LastName,-8} | {student.FirstName,-6} | {studentInstitute.Name,-9} | {studentCourse.Number,-4} | {studentGroup.Name,-6} | {grades,-8} | {student.AverageGrade,-8:F2} |");
                        }
                    }
                }
            }
            Console.WriteLine("==================================================================================");
        }

        // Поиск и удаление студентов с 2+ двойками
        static void FindAndRemoveStudentsWithTwoOrMoreTwos()
        {
            var studentsToRemove = institutes.SelectMany(i => i.Students)
                                           .Where(s => s.TwosCount >= 2)
                                           .ToList();

            if (studentsToRemove.Count == 0)
            {
                Console.WriteLine("Студентов с двумя и более двойками не найдено.");
                return;
            }

            Console.WriteLine("НАЙДЕНЫ СТУДЕНТЫ С 2+ ДВОЙКАМИ:");
            Console.WriteLine("==============================================================");

            foreach (var student in studentsToRemove)
            {
                // Находим информацию о студенте
                var institute = institutes.First(i => i.Students.Contains(student));
                var course = institute.Courses.First(c => c.Groups.Any(g => g.Students.Contains(student)));
                var group = course.Groups.First(g => g.Students.Contains(student));

                string grades = string.Join(", ", student.Grades);
                Console.WriteLine($"{student.LastName} {student.FirstName} - {institute.Name}, {course.Number} курс, группа {group.Name}");
                Console.WriteLine($"Оценки: {grades} (Двоек: {student.TwosCount})");
                Console.WriteLine("--------------------------------------------------------------");
            }

            Console.Write($"\nУдалить этих {studentsToRemove.Count} студентов? (y/n): ");
            string confirmation = Console.ReadLine();

            if (confirmation.ToLower() == "y")
            {
                // Удаляем студентов из всех групп и институтов
                foreach (var student in studentsToRemove)
                {
                    foreach (var institute in institutes)
                    {
                        institute.Students.Remove(student);
                        foreach (var course in institute.Courses)
                        {
                            foreach (var group in course.Groups)
                            {
                                group.Students.Remove(student);
                            }
                        }
                    }
                }

                Console.WriteLine("Студенты успешно удалены!");
                SaveDataToFile("students.txt");
            }
            else
            {
                Console.WriteLine("Удаление отменено.");
            }
        }

        // Добавление нового студента
        static void AddNewStudent()
        {
            Console.WriteLine("ДОБАВЛЕНИЕ НОВОГО СТУДЕНТА:");

            Console.Write("Фамилия: ");
            string lastName = Console.ReadLine();

            Console.Write("Имя: ");
            string firstName = Console.ReadLine();

            Console.Write("Институт: ");
            string instituteName = Console.ReadLine();

            Console.Write("Курс: ");
            if (!int.TryParse(Console.ReadLine(), out int courseNumber))
            {
                Console.WriteLine("Неверный формат курса!");
                return;
            }

            Console.Write("Группа: ");
            string groupName = Console.ReadLine();

            Console.WriteLine("Введите оценки через запятую (например: 5,4,3,5): ");
            string gradesInput = Console.ReadLine();
            string[] gradeStrings = gradesInput.Split(',');

            // Создаем студента
            Student student = new Student
            {
                LastName = lastName,
                FirstName = firstName
            };

            foreach (string gradeStr in gradeStrings)
            {
                if (int.TryParse(gradeStr.Trim(), out int grade) && grade >= 2 && grade <= 5)
                {
                    student.Grades.Add(grade);
                }
            }

            // Находим или создаем институт
            var institute = institutes.FirstOrDefault(i => i.Name == instituteName);
            if (institute == null)
            {
                institute = new Institute { Name = instituteName };
                institutes.Add(institute);
            }

            // Находим или создаем курс
            var course = institute.Courses.FirstOrDefault(c => c.Number == courseNumber);
            if (course == null)
            {
                course = new Course { Number = courseNumber };
                institute.Courses.Add(course);
            }

            // Находим или создаем группу
            var group = course.Groups.FirstOrDefault(g => g.Name == groupName);
            if (group == null)
            {
                group = new Group { Name = groupName };
                course.Groups.Add(group);
            }

            // Добавляем студента
            group.Students.Add(student);
            institute.Students.Add(student);

            Console.WriteLine("Студент успешно добавлен!");
        }

        // Вывод информации об институтах и курсах
        static void DisplayInstitutesAndCourses()
        {
            if (institutes.Count == 0)
            {
                Console.WriteLine("Нет данных об институтах.");
                return;
            }

            Console.WriteLine("ИНФОРМАЦИЯ ОБ ИНСТИТУТАХ И КУРСАХ:");
            Console.WriteLine("================================================");

            foreach (var institute in institutes)
            {
                Console.WriteLine($"Институт: {institute.Name}");
                Console.WriteLine($"Всего студентов: {institute.Students.Count}");
                Console.WriteLine("Курсы и группы:");

                foreach (var course in institute.Courses)
                {
                    Console.WriteLine($"  {course.Number} курс:");
                    foreach (var group in course.Groups)
                    {
                        Console.WriteLine($"    Группа {group.Name}: {group.Students.Count} студентов");
                    }
                }
                Console.WriteLine("------------------------------------------------");
            }
        }

        // Вывод информации о предметах
        static void DisplaySubjects()
        {
            // Инициализируем предметы если их нет
            if (subjects.Count == 0)
            {
                subjects.AddRange(new[]
                {
                    new Subject { Name = "Математика", Departments = new List<string> { "Кафедра математики" } },
                    new Subject { Name = "Программирование", Departments = new List<string> { "Кафедра информатики" } },
                    new Subject { Name = "Физика", Departments = new List<string> { "Кафедра физики" } }
                });
            }

            Console.WriteLine("ИНФОРМАЦИЯ О ПРЕДМЕТАХ:");
            Console.WriteLine("================================================");

            foreach (var subject in subjects)
            {
                Console.WriteLine($"Предмет: {subject.Name}");
                Console.WriteLine($"Кафедры: {string.Join(", ", subject.Departments)}");
                Console.WriteLine("------------------------------------------------");
            }
        }
    }
}