## Span
- No copying - just references existing memory
- Stack-allocated - very fast, no garbage collection
- Safe - bounds checking prevents errors
- In the example, you're NOT creating a new array. You're creating a pointer/reference that looks directly at the original data array's memory.

## InlineArray
### Normal: Two separate memory locations
- Stack: [NormalBuffer struct: reference pointer]
- Heap:  [Array object with metadata + 8 integers]

### Fixed: One contiguous block
- Stack: [Buffer struct: 8 integers inline]

