// C#/TS OOP(클래스/상속/인터페이스)
// interface = 추상화
export interface ImageFilter {
  apply(pixels: Uint8Array, width: number, height: number): void;
}

// 재사용 + 캡슐화: private 상태 + 공통 검증
export abstract class ImageFilterBase implements ImageFilter {
  #kernelSize: number;

  protected get kernelSize() {
    return this.#kernelSize;
  }

  constructor(kernelSize: number) {
    if (kernelSize < 1 || kernelSize % 2 === 0) {
      throw new Error("KernelSize must be odd and >= 1");
    }
    this.#kernelSize = kernelSize;
  }

  apply(pixels: Uint8Array, width: number, height: number): void {
    if (pixels.length !== width * height) {
      throw new Error("Buffer size mismatch.");
    }
    this.onApply(pixels, width, height);
  }

  protected abstract onApply(
    pixels: Uint8Array,
    width: number,
    height: number
  ): void;
}

// 구체 클래스 1
export class BoxBlurFilter extends ImageFilterBase {
  constructor(kernelSize: number) {
    super(kernelSize);
  }
  protected onApply(pixels: Uint8Array, width: number, height: number): void {
    {
      console.log("BoxBlurFilter onApply 호출됨!");
      console.log(`Width: ${width}, Height: ${height}`);
      console.log(`Pixel buffer length: ${pixels.length}`);

      // 픽셀 값 앞쪽 일부만 출력 (예: 10개)
      const sample = Array.from(pixels.slice(0, 10));
      console.log("First 10 pixels:", sample);
    }
  }
}

// 구체 클래스 2
export class MedianFilter extends ImageFilterBase {
  constructor(kernelSize: number) {
    super(kernelSize);
  }
  protected onApply(pixels: Uint8Array, width: number, height: number): void {
    console.log("MedianFilter onApply 호출됨!");
    console.log(`Width: ${width}, Height: ${height}`);
    console.log(`Pixel buffer length: ${pixels.length}`);

    // 픽셀 값 앞쪽 일부만 출력 (예: 10개)
    const sample = Array.from(pixels.slice(0, 10));
    console.log("First 10 pixels:", sample);
  }
}

// 다형성: Filter[]
export class FilterPipeline {
  private filters: ImageFilter[] = [];
  add(filter: ImageFilter) {
    this.filters.push(filter);
    return this;
  }
  run(pixels: Uint8Array, width: number, height: number) {
    for (const f of this.filters) f.apply(pixels, width, height);
  }
}

// 실행 예시
const w = 640,
  h = 480;
const buf = new Uint8Array(w * h);
const pipeline = new FilterPipeline()
  .add(new BoxBlurFilter(3))
  .add(new MedianFilter(5));

pipeline.run(buf, w, h);
console.log("Filters applied.");
