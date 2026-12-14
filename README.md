# Uranyum

> A (soon to be) self-hosted, statically typed, compiled programming language powered by LLVM.

**Uranyum** compiles `.urn` source files down to native executables using an LLVM IR backend and Clang.

---

## Features

- **Statically Typed:** Explicit type declarations (e.g., `i32`).
- **Arithmetic & Precedence:** Full support for arithmetic expressions (`+`, `-`, `*`, `/`) and nested parentheses.
- **LLVM Backend:** Compiles directly to LLVM IR for native performance.

---

## Prerequisites

Make sure you have the following installed and available in your `PATH`:

- **Clang** (used for assembling and linking the generated LLVM IR)
- **.NET SDK** (to build the `fission` compiler from source, if applicable)

---

## Quick Start

### 1. Write a program (`main.urn`)

```zig
// This is a comment and will be ignored by the compiler
var i32 a = 3 * (10 - (4 + 5));
var i32 b = a;
ret b;
```

### 2. Compile

Use the `fission` compiler to compile your `.urn` file:

```bash
fission main.urn
```

### 3. Run

Execute the compiled binary and check the exit code:

```bash
# Windows (CMD)
main.exe
echo %ERRORLEVEL% # Outputs: 3
```

---

## Roadmap

- [x] Basic types & variable declarations (`var i32`)
- [x] Arithmetic expressions with operator precedence & parentheses
- [x] LLVM IR code generation
- [ ] Unary operators (`-x`)
- [ ] Control flow (`if` / `else`, `while`)
- [ ] Functions & function calls
- [ ] Self-hosting compiler written in Uranyum
