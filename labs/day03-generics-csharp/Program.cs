using System;
using System.Collections.Generic;
using System.Linq;

// 문제에 필요한 레코드(데이터 구조)들을 미리 정의합니다.
public record Student(string Name, List<int> Scores);
public record Book(string Title, int Year);
public record Author(string Name, List<Book> Books);
public record User(int Id, string Name, string Email);
public record Sale(string Category, string ProductName, double Price, int Quantity);
public record Employee(int Id, string Name);
// 문제 4의 결과를 담을 레코드
public record CategorySummary(string Category, double TotalRevenue, string TopProduct);

public class Program
{
    public static void Main()
    {
        // =================================================================
        // ## 문제 1: 특정 조건을 만족하는 항목 찾기 (Any) ##
        // =================================================================
        Console.WriteLine("## 문제 1: 90점 이상 과목이 있는 학생 찾기 ##");
        var students = new List<Student>
        {
            new("Alice", new List<int> { 80, 85, 88 }),
            new("Bob", new List<int> { 92, 85, 89 }),
            new("Charlie", new List<int> { 75, 78, 82 }),
            new("David", new List<int> { 88, 95, 90 }),
        };

        // TODO: 90점 이상인 점수가 하나라도 있는 학생들의 이름을 찾아보세요.
        var topPerformers = students
        .Where(students => students.Scores.Any(score => score >= 90))
        .Select(students => students.Name)
        .ToList(); // 이 줄을 자신의 LINQ 코드로 바꾸세요.

        // --- 테스트 코드 ---

        var expected1 = new List<string> { "Bob", "David" };
        RunTest(1, expected1, topPerformers);


        // =================================================================
        // ## 문제 2: 중첩된 리스트 펼치기 (SelectMany) ##
        // =================================================================
        Console.WriteLine("## 문제 2: 2000년 이후 출판된 모든 책 제목 ##");
        var authors = new List<Author>
        {
            new("Kim", new List<Book> { new("인공지능이란 무엇인가", 1998), new("미래의 로봇들", 2005) }),
            new("Lee", new List<Book> { new("C# 프로그래밍", 2010), new("LINQ 마스터", 2015) }),
            new("Park", new List<Book> { new("데이터베이스 기초", 1995) }),
        };

        // TODO: 2000년 이후 출판된 모든 책 제목을 하나의 리스트로 만드세요.
        var recentBookTitles
            = authors.SelectMany(
                author => author.Books.Where(book => book.Year >= 2000),
                (author, book) => book.Title)
                .ToList();
                 // 이 줄을 자신의 LINQ 코드로 바꾸세요.

        // --- 테스트 코드 ---
        var expected2 = new List<string> { "미래의 로봇들", "C# 프로그래밍", "LINQ 마스터" };
        RunTest(2, expected2, recentBookTitles);


        // =================================================================
        // ## 문제 3: 빠른 조회를 위한 딕셔너리 생성 (ToDictionary) ##
        // =================================================================
        Console.WriteLine("## 문제 3: 사용자 리스트를 Dictionary로 변환 ##");
        //public record User(int Id, string Name, string Email);
        var users = new List<User>
        {
            new(101, "Alice", "alice@example.com"),
            new(102, "Bob", "bob@example.com"),
            new(103, "Charlie", "charlie@example.com"),
        };

        // TODO: 사용자 리스트를 Id가 키인 Dictionary로 변환하세요.
        var userDictionary = users.ToDictionary(user => user.Id);

        // --- 테스트 코드 ---
        TestProblem3(userDictionary);

        // =================================================================
        // ## 문제 4: 고급 그룹화 및 집계 ##
        // =================================================================
        Console.WriteLine("## 문제 4: 카테고리별 총매출액과 최고 판매 제품 ##");
        //Sale(string Category, string ProductName, double Price, int Quantity);
        var sales = new List<Sale>
        {
            new("음료", "콜라", 1500, 100), new("과자", "감자칩", 5000, 120),
            new("음료", "사이다", 1400, 110), new("과자", "초코파이", 4000, 90),
            new("음료", "오렌지주스", 2000, 80),
        };

        // TODO: 카테고리별 총매출액과 최고 판매 제품명을 계산하세요.
        var categorySummary = sales
                                .GroupBy(sales => sales.Category)
                                .Select(group => new CategorySummary(
                                                        group.Key,
                                                        group.Sum(sale => sale.Price * sale.Quantity),
                                                        group.OrderByDescending(sale => sale.Price * sale.Quantity)
                                                            .First().ProductName
                                ));// 이 줄을 자신의 LINQ 코드로 바꾸세요.
            

        // --- 테스트 코드 ---
        var expected4 = new HashSet<CategorySummary>
        {
            new("음료", 464000, "오렌지주스"), new("과자", 960000, "감자칩")
        };
        RunTest(4, expected4, categorySummary.ToHashSet());


        // =================================================================
        // ## 문제 5: 두 리스트의 차이 찾기 (Except) ##
        // =================================================================
        Console.WriteLine("## 문제 5: 교육 미이수 사원 찾기 ##");
        var allEmployees = new List<Employee>
        {
            new(1, "Alice"), new(2, "Bob"), new(3, "Charlie"), new(4, "David"),
        };
        var trainedEmployees = new List<Employee> { new(1, "Alice"), new(3, "Charlie"), };

        // TODO: 교육을 이수하지 않은 사원을 찾아보세요.
        var untrainedEmployees = Enumerable.Empty<Employee>(); // 이 줄을 자신의 LINQ 코드로 바꾸세요.

        // --- 테스트 코드 ---
        var expected5 = new HashSet<Employee> { new(2, "Bob"), new(4, "David") };
        RunTest(5, expected5, untrainedEmployees.ToHashSet());
    }

    private static void Select(Func<object, object> value)
    {
        throw new NotImplementedException();
    }

    // --- 테스트를 위한 헬퍼 함수들 ---
    public static void RunTest<T>(int problemNum, IEnumerable<T> expected, IEnumerable<T> actual)
    {
        bool success = expected.SequenceEqual(actual);
        if (success)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[문제 {problemNum} 성공!]");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[문제 {problemNum} 실패!]");
            Console.WriteLine($"  - 예상 결과: [ {string.Join(", ", expected)} ]");
            Console.WriteLine($"  - 실제 결과: [ {string.Join(", ", actual)} ]");
            Console.ResetColor();
        }
        Console.WriteLine();
    }
    
    public static void RunTest<T>(int problemNum, HashSet<T> expected, HashSet<T> actual)
    {
        bool success = expected.SetEquals(actual);
        if (success)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[문제 {problemNum} 성공!]");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[문제 {problemNum} 실패!]");
            Console.WriteLine($"  - 예상 결과 (순서 무관): [ {string.Join(", ", expected)} ]");
            Console.WriteLine($"  - 실제 결과 (순서 무관): [ {string.Join(", ", actual)} ]");
            Console.ResetColor();
        }
        Console.WriteLine();
    }

    public static void TestProblem3(Dictionary<int, User> actual)
    {
        bool success = actual.Count == 3 &&
                       actual.ContainsKey(102) &&
                       actual[102].Name == "Bob";
        if (success)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("[문제 3 성공!]");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("[문제 3 실패!]");
            Console.WriteLine("  - Dictionary가 올바르게 생성되지 않았습니다.");
            Console.ResetColor();
        }
        Console.WriteLine();
    }
}