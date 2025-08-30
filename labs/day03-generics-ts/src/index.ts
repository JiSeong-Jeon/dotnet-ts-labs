// C#/TS 제네릭/컬렉션
// tsconfig: "target": "ES2020" 이상 가정

type TestCase = { input: number[]; avg: number; max: number };

// ✅ 여기에 네 구현을 꽂아 사용하세요.
// TODO: 구현
function calcAvgMax(arr: number[]): { average: number; max: number } {
  if (arr.length === 0) {
    return { average: 0, max: -Infinity };
  }

  // reduce로 합계를 구합니다.
  const sum = arr.reduce((acc, val) => acc + val, 0);
  const average = sum / arr.length;

  const max = Math.max(...arr);

  return { average, max };
}

const cases: TestCase[] = [
  { input: [10], avg: 10, max: 10 },
  { input: [0, 0, 0], avg: 0, max: 0 },
  { input: [1, 2, 3, 4, 5], avg: 3, max: 5 },
  { input: [-5, -1, -3], avg: -3, max: -1 },
  { input: [100, 50], avg: 75, max: 100 },
  { input: [2, 2, 2, 2, 2, 2], avg: 2, max: 2 },
  { input: [1, 1000, -1000, 500, -500], avg: 0.2, max: 1000 },
  { input: [0.1, 0.2, 0.3], avg: 0.2, max: 0.3 },
  { input: [3.5, 2.5], avg: 3, max: 3.5 },
  { input: [1e6, 2e6, 3e6], avg: 2e6, max: 3e6 },
  { input: [-0.1, -0.2, -0.3, -0.4], avg: -0.25, max: -0.1 },
  { input: [7, 8, 9, 10, 11, 12, 13, 14], avg: 10.5, max: 14 },
  { input: [42], avg: 42, max: 42 },
  { input: [1e-12, 0], avg: 5e-13, max: 1e-12 },
  { input: [9, -9, 9, -9], avg: 0, max: 9 },
  {
    input: [0.3333333, 0.3333333, 0.3333334],
    avg: 0.3333333333333333,
    max: 0.3333334,
  },
  { input: [5, 5.5, 6, 6.5, 7], avg: 6, max: 7 },
  { input: [-1000, 0, 1000, 2000], avg: 500, max: 2000 },
  { input: [2, 3, 5, 7, 11, 13, 17, 19], avg: 9.625, max: 19 },
  { input: [1.25, 1.5, 1.75, 2.0, 2.25], avg: 1.75, max: 2.25 },
];

const EPS = 1e-9;

function nearlyEqual(a: number, b: number, eps: number): boolean {
  const diff = Math.abs(a - b);
  if (a === b) return true;
  const scale = Math.max(1, Math.max(Math.abs(a), Math.abs(b)));
  return diff <= eps * scale || diff <= eps;
}

let passed = 0;

cases.forEach((tc, idx) => {
  // 👉 네 구현 호출
  const { average, max } = calcAvgMax(tc.input); // <- 네 함수명/시그니처에 맞춰 수정

  const okAvg = nearlyEqual(average, tc.avg, EPS);
  const okMax = nearlyEqual(max, tc.max, EPS);

  if (okAvg && okMax) {
    passed++;
  } else {
    console.log(`[FAIL] Case #${idx + 1}`);
    console.log(`  Expected avg=${tc.avg}, max=${tc.max}`);
    console.log(`  Actual   avg=${average}, max=${max}`);
  }
});

console.log(`\nPassed ${passed}/${cases.length} cases.`);
