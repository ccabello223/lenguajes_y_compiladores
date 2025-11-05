import math, time

n = int(input("Ingrese el valor de n: "))
x = float(input("Ingrese el valor de x: "))

inicio = time.time()

coef = [math.comb(n, k) for k in range(n + 1)]

print(f"(x + 1)^{n} = ", end="")
for i, c in enumerate(coef):
    if i > 0:
        print(" + ", end="")
    exp = n - i
    print(f"{c}" + (f"x^{exp}" if exp > 0 else ""), end="")
print()

resultado = 0
print("\nCálculo paso a paso:")
for i, c in enumerate(coef):
    exp = n - i
    term = c * (x ** exp)
    resultado += term
    print(f"Término {i}: {c} * {x}^{exp} = {term}")

print(f"\nResultado f({x}) = {resultado}")

fin = time.time()

# Guardar en archivo
with open("resultado_python.txt", "w") as f:
    f.write(f"n={n}\nTiempo de ejecución: {fin - inicio} segundos\n")
    f.write(f"Resultado f({x}) = {resultado}\n")
