// C#/TS OOP(클래스/상속/인터페이스)
using System;
using System.Collections.Generic;

public interface IImageFilter
{
    // 추상화: 어떤 픽셀 버퍼든 "Apply" 계약만 알면 됨
    void Apply(Span<byte> pixels, int width, int height);
}

// 재사용 + 캡슐화: 공통 설정/검증은 베이스에서 제공
public abstract class ImageFilterBase : IImageFilter
{
    private int _kernelSize; // 캡슐화: 외부에서 직접 건드릴 수 없음
    protected int KernelSize => _kernelSize;

    protected ImageFilterBase(int kernelSize)
    {
        if (kernelSize < 1 || kernelSize % 2 == 0)
            throw new ArgumentException("KernelSize must be odd and >= 1");
        _kernelSize = kernelSize;
    }

    // 템플릿 메서드 패턴: 공통 준비 → 개별 구현 호출
    public void Apply(Span<byte> pixels, int width, int height)
    {
        if (pixels.Length != width * height) // 예: 8bit 그레이스케일 가정
            throw new ArgumentException("Buffer size mismatch.");
        OnApply(pixels, width, height);
    }

    // 상속: 자식이 구체 알고리즘만 구현
    protected abstract void OnApply(Span<byte> pixels, int width, int height);
}

// 구체 클래스 1: 평균(박스) 블러
public sealed class BoxBlurFilter : ImageFilterBase
{
    public BoxBlurFilter(int kernelSize) : base(kernelSize) {}

    protected override void OnApply(Span<byte> pixels, int width, int height)
    {
        // 데모용: 아주 단순화된 스텁(실제 구현은 생략)
        // ... 커널 합산/평균 로직 ...
        Console.WriteLine("BoxBlurFilter OnApply 호출됨!");
        Console.WriteLine($"Width: {width}, Height: {height}");
        Console.WriteLine($"Pixel buffer length: {pixels.Length}");
    }
}

// 구체 클래스 2: 미디안 필터
public sealed class MedianFilter : ImageFilterBase
{
    public MedianFilter(int kernelSize) : base(kernelSize) {}

    protected override void OnApply(Span<byte> pixels, int width, int height)
    {
        // 데모용 스텁
        // ... 윈도우 정렬 후 중앙값 대입 ...
        Console.WriteLine("MedianFilter OnApply 호출됨!");
        Console.WriteLine($"Width: {width}, Height: {height}");
        Console.WriteLine($"Pixel buffer length: {pixels.Length}");
    }
}

// 다형성 활용: 필터 파이프라인
public sealed class FilterPipeline
{
    private readonly List<IImageFilter> _filters = new();

    public FilterPipeline Add(IImageFilter filter)
    {
        _filters.Add(filter);
        return this;
    }

    public void Run(Span<byte> pixels, int width, int height)
    {
        foreach (var f in _filters)
            f.Apply(pixels, width, height);
    }
}

public class Program
{
    public static void Main()
    {
        var width = 640; var height = 480;
        byte[] buffer = new byte[width * height]; // 테스트 버퍼

        var pipeline = new FilterPipeline()
            .Add(new BoxBlurFilter(kernelSize: 3))
            .Add(new MedianFilter(kernelSize: 5)); // 서로 다른 타입이지만 같은 계약(IImageFilter)

        pipeline.Run(buffer, width, height);
        Console.WriteLine("Filters applied.");
    }
}
