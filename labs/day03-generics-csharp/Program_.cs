////////////////////////////LIST<T>/////////////////////////////
// using System;
// using System.Collections.Generic;
// using System.Diagnostics.CodeAnalysis;

// class Program
// {
//     // ✅ 여기에 네 구현을 꽂아 사용하세요.
//     // TODO: 구현 (예: 튜플 반환)
//     public static (double average, double max) CalcAvgMax(double[] arr)
//     {
//         double sum = 0;

//         double max = double.MinValue;

//         foreach (var s in arr)
//         {
//             sum += s;

//             if (s > max) max = s;
//         }

//         double average = sum / arr.Length;
//         return (average, max);
//     }

//     static void Main()
//     {
//         var cases = new List<(double[] input, double avg, double max)>
//         {
//             (new double[]{10}, 10, 10),
//             (new double[]{0,0,0}, 0, 0),
//             (new double[]{1,2,3,4,5}, 3, 5),
//             (new double[]{-5,-1,-3}, -3, -1),
//             (new double[]{100,50}, 75, 100),
//             (new double[]{2,2,2,2,2,2}, 2, 2),
//             (new double[]{1,1000,-1000,500,-500}, 0.2, 1000),
//             (new double[]{0.1,0.2,0.3}, 0.2, 0.3),
//             (new double[]{3.5,2.5}, 3, 3.5),
//             (new double[]{1e6,2e6,3e6}, 2e6, 3e6),
//             (new double[]{-0.1,-0.2,-0.3,-0.4}, -0.25, -0.1),
//             (new double[]{7,8,9,10,11,12,13,14}, 10.5, 14),
//             (new double[]{42}, 42, 42),
//             (new double[]{1e-12,0}, 5e-13, 1e-12),
//             (new double[]{9,-9,9,-9}, 0, 9),
//             (new double[]{0.3333333,0.3333333,0.3333334}, 0.3333333333333333, 0.3333334),
//             (new double[]{5,5.5,6,6.5,7}, 6, 7),
//             (new double[]{-1000,0,1000,2000}, 500, 2000),
//             (new double[]{2,3,5,7,11,13,17,19}, 9.625, 19),
//             (new double[]{1.25,1.5,1.75,2.0,2.25}, 1.75, 2.25),
//         };

//         const double EPS = 1e-9;
//         int passed = 0;

//         for (int i = 0; i < cases.Count; i++)
//         {
//             var (input, expAvg, expMax) = cases[i];

//             // 👉 네 구현 호출
//             var (avg, max) = CalcAvgMax(input); // <- 여기에 네 함수명/시그니처 맞추기

//             bool okAvg = NearlyEqual(avg, expAvg, EPS);
//             bool okMax = NearlyEqual(max, expMax, EPS);

//             if (okAvg && okMax) { passed++; }
//             else
//             {
//                 Console.WriteLine($"[FAIL] Case #{i+1}");
//                 Console.WriteLine($"  Expected avg={expAvg}, max={expMax}");
//                 Console.WriteLine($"  Actual   avg={avg}, max={max}");
//             }
//         }

//         Console.WriteLine($"\nPassed {passed}/{cases.Count} cases.");
//     }

//     static bool NearlyEqual(double a, double b, double eps)
//     {
//         double diff = Math.Abs(a - b);
//         if (a == b) return true;
//         double scale = Math.Max(1.0, Math.Max(Math.Abs(a), Math.Abs(b)));
//         return diff <= eps * scale || diff <= eps;
//     }

//     // 샘플 시그니처(참고): 네 구현을 여기에 붙여도 됩니다.
//     // static (double average, double max) CalcAvgMax(double[] arr) =>
//     //     throw new NotImplementedException();
// }

/////////////////////////////////LINQ//////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////
// using System;
// using System.Collections.Generic;
// using System.Globalization;
// using System.Linq;
// using System.Security.Cryptography.X509Certificates;

// record Reading(string Room, double Value, DateTimeOffset Ts);
// public record Product(int Id, string Name, int Cid);
// public record Category(int Id, string Name);
// public record ActivityLog(string UserName, string Action, DateTimeOffset Timestamp);

// class Program
// {
//     // TODO: 구현하세요.
//     /*static IEnumerable<(string Room, double Avg)> Top3Avg(IEnumerable<Reading> readings, DateTimeOffset now)
//     {
//         var avgRoom = readings
//         .Where(r => (now - r.Ts).TotalMinutes <= 10)
//         .GroupBy(r => r.Room).Select(g => (g.Key, g.Average(reading => reading.Value)))
//         .OrderByDescending(p => p.Item2)
//         .Take(3);

//         return avgRoom;
//     }

//     static void Main()
//     {
//         var now = DateTimeOffset.Parse("2025-08-21T12:00:00+09:00", null, DateTimeStyles.AssumeUniversal);

//         var readings = new List<Reading>
//         {
//             new("Room-1",10.0, DateTimeOffset.Parse("2025-08-21T11:58:00+09:00")),
//             new("Room-1",14.0, DateTimeOffset.Parse("2025-08-21T11:55:00+09:00")),
//             new("Room-1", 9.0, DateTimeOffset.Parse("2025-08-21T11:49:00+09:00")), // exclude

//             new("Room-2",20.0, DateTimeOffset.Parse("2025-08-21T11:59:00+09:00")),
//             new("Room-2",22.0, DateTimeOffset.Parse("2025-08-21T11:57:00+09:00")),
//             new("Room-2",18.0, DateTimeOffset.Parse("2025-08-21T11:40:00+09:00")), // exclude

//             new("Room-3", 7.0, DateTimeOffset.Parse("2025-08-21T11:56:00+09:00")),
//             new("Room-3", 8.0, DateTimeOffset.Parse("2025-08-21T11:54:00+09:00")),
//             new("Room-3", 9.0, DateTimeOffset.Parse("2025-08-21T11:52:00+09:00")),

//             new("Room-4",30.0, DateTimeOffset.Parse("2025-08-21T11:45:00+09:00")), // exclude
//             new("Room-4",25.0, DateTimeOffset.Parse("2025-08-21T12:00:00+09:00")),
//             new("Room-4",26.0, DateTimeOffset.Parse("2025-08-21T11:51:00+09:00")),
//         };

//         var got = Top3Avg(readings, now).ToList();
//         var exp = new List<(string Room, double Avg)>
//         {
//             ("Room-4", 25.5), ("Room-2", 21.0), ("Room-1", 12.0)
//         };

//         AssertEqual(exp, got);
//         Console.WriteLine("LINQ test passed.");
//     }

//     static void AssertEqual(List<(string Room, double Avg)> exp, List<(string Room, double Avg)> got)
//     {
//         const double EPS = 1e-9;
//         if (exp.Count != got.Count) throw new Exception("Count mismatch");
//         for (int i = 0; i < exp.Count; i++)
//         {
//             if (exp[i].Room != got[i].Room) throw new Exception($"Room mismatch at {i}");
//             if (Math.Abs(exp[i].Avg - got[i].Avg) > EPS) throw new Exception($"Avg mismatch at {i}");
//         }
//     }
//     */

//     // 레코드 정의
//     //문제 2
//     /*static void Main()
//     {
//         var products = new List<Product>
//         {
//             new(1, "콜라", 10),
//             new(2, "감자칩", 20),
//             new(3, "사이다", 10),
//             new(4, "초콜릿", 20),
//             new(5, "오렌지주스", 10),
//         };

//         var categories = new List<Category>
//         {
//             new(10, "음료"),
//             new(20, "과자"),
//             new(30, "아이스크림"),
//         };

//         // 데이터 목록


//         // TODO: 여기에 LINQ 코드를 작성하여 아래와 같은 결과를 만드세요.
//         // (제품명, 카테고리명) 튜플의 목록
//         var results = products.Join(
//             categories,
//             p => p.Cid,
//             c => c.Id,
//             (p, c) => (p.Name, c.Name)
//             );

//         foreach (var result in results)
//         {
//             Console.WriteLine(result);
//         }

//         // 예상 결과:
//         // [("콜라", "음료"), ("감자칩", "과자"), ("사이다", "음료"), 
//         //  ("초콜릿", "과자"), ("오렌지주스", "음료")]
//     }
//     */
//     //문제 3 (UserName, ActionCount, LastActivity) 속성을 가진 객체 목록 만들기
//     /*static void Main()
//     {
//         // 레코드 정의

//         // 데이터 목록
//         var logs = new List<ActivityLog>
//     {
//         new("Alice", "Login", DateTimeOffset.Parse("2025-08-23T10:00:00Z")),
//         new("Bob", "Login", DateTimeOffset.Parse("2025-08-23T10:01:00Z")),
//         new("Alice", "ViewPage", DateTimeOffset.Parse("2025-08-23T10:02:00Z")),
//         new("Charlie", "Login", DateTimeOffset.Parse("2025-08-23T10:03:00Z")),
//         new("Alice", "Logout", DateTimeOffset.Parse("2025-08-23T10:05:00Z")),
//         new("Bob", "ViewPage", DateTimeOffset.Parse("2025-08-23T10:06:00Z")),
//     };

//         // TODO: 여기에 LINQ 코드를 작성하여 아래와 같은 결과를 만드세요.
//         // (UserName, ActionCount, LastActivity) 속성을 가진 객체 목록
//         var summary = logs
//         .GroupBy(g => g.UserName)
//         .Select(
//             g => new
//             {
//                 UserName = g.Key,
//                 ActionCount = g.Count(),
//                 LastActivity = g.Max(log => log.Timestamp)
//             }
//         );

//         foreach (var v in summary.ToList())
//         {
//             Console.WriteLine(v);
//         }


//     }
//     */
// }

