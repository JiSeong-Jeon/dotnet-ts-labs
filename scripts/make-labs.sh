# scripts/make-labs.sh
# 사용법:
#   chmod +x scripts/make-labs.sh
#   ./scripts/make-labs.sh

#!/bin/bash
set -euo pipefail

SOLUTION="dotnet-ts-labs.sln"

# 루트 점검
if [[ ! -f "$SOLUTION" ]]; then
  echo "❌ $SOLUTION 파일이 없습니다. 레포 루트(dotnet-ts-labs/)에서 실행하세요."
  exit 1
fi

mkdir -p labs

# Bash 3.2 호환: 평범한 배열 2개(키/제목)로 매핑
KEYS=(
  day02-oop
  day03-generics
  day04-async
  day05-pinvoke-basics
  day06-cppcli-intro
  day07-streams-iasync
  day08-grpc-proto
  day09-grpc-client
  day10-avalonia-basics
  day11-electron-basics
  day12-logging-errors
  day13-publish-metrics
  day14-wpf-streaming-notes
)

TITLES=(
  "C#/TS OOP(클래스/상속/인터페이스)"
  "C#/TS 제네릭/컬렉션"
  "C#/TS 비동기/async-await"
  "P/Invoke 기초 (개념 연습: 콘솔)"
  "C++/CLI 개념 정리 (코드 스켈레톤)"
  "IAsyncEnumerable / 스트림"
  "gRPC Proto 설계 기초"
  "gRPC .NET 클라이언트 연습"
  "Avalonia 기초(맥 가능) *콘솔로 간단 실습"
  "Electron + TS 기초"
  "로깅/예외 패턴 정리"
  "배포/간단 성능 측정(콘솔)"
  "WPF 스트리밍 개념 정리(맥에선 코드 노트)"
)

echo "🚀 labs Day02~Day14 스캐폴딩 시작..."

# 배열 길이 일치 확인(안전)
if [[ ${#KEYS[@]} -ne ${#TITLES[@]} ]]; then
  echo "❌ 내부 매핑 길이가 다릅니다. 스크립트를 확인하세요."
  exit 1
fi

for i in "${!KEYS[@]}"; do
  key="${KEYS[$i]}"
  title="${TITLES[$i]}"

  # 1) C# 콘솔 프로젝트
  CS_NAME="${key}-csharp"
  CS_DIR="labs/${CS_NAME}"
  CS_PROJ="${CS_DIR}/${CS_NAME}.csproj"

  if [[ -d "$CS_DIR" ]]; then
    echo "↩️  (존재) $CS_DIR"
  else
    echo "🟦 C# 생성: $CS_NAME  — ${title}"
    dotnet new console -n "$CS_NAME" -o "$CS_DIR" >/dev/null
    cat > "${CS_DIR}/Program.cs" <<EOF
// ${title}
using System;

Console.WriteLine("Hello from ${CS_NAME}!");
EOF
  fi

  # 솔루션에 등록(중복 방지)
  if ! dotnet sln "$SOLUTION" list | grep -q "${CS_NAME}.csproj"; then
    echo "➕ .sln 등록: ${CS_NAME}"
    dotnet sln "$SOLUTION" add "$CS_PROJ" >/dev/null
  else
    echo "↩️  (존재) .sln 내 ${CS_NAME}"
  fi

  # 2) TypeScript 미니 프로젝트(별도 npm install 필요)
  TS_NAME="${key}-ts"
  TS_DIR="labs/${TS_NAME}"
  if [[ -d "$TS_DIR" ]]; then
    echo "↩️  (존재) $TS_DIR"
  else
    echo "🟨 TS 생성: $TS_NAME  — ${title}"
    mkdir -p "${TS_DIR}/src"

    cat > "${TS_DIR}/package.json" <<EOF
{
  "name": "${TS_NAME}",
  "version": "0.1.0",
  "private": true,
  "type": "module",
  "scripts": {
    "build": "tsc -p tsconfig.json",
    "start": "node dist/index.js",
    "dev": "tsx src/index.ts"
  },
  "devDependencies": {
    "typescript": "^5.5.0",
    "tsx": "^4.16.0"
  }
}
EOF

    cat > "${TS_DIR}/tsconfig.json" <<EOF
{
  "compilerOptions": {
    "target": "ES2022",
    "module": "ES2022",
    "moduleResolution": "Bundler",
    "outDir": "dist",
    "strict": true
  },
  "include": ["src"]
}
EOF

    cat > "${TS_DIR}/src/index.ts" <<EOF
// ${title}
console.log("Hello from ${TS_NAME}!");
EOF
  fi

done

echo "✅ 생성 완료!"
echo "ℹ️  C# 프로젝트는 .sln에 모두 등록되었습니다."
echo "ℹ️  TS 프로젝트는 각 디렉터리에서 'npm install' 후 사용하세요."
