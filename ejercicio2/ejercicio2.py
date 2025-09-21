nota = float(input("Ingrese una nota (0-20): "))
clasificacion = ""

if nota < 0 or nota > 20:
    print("La nota debe estar entre 0 y 20.")

if nota >= 0 and nota <= 10:
    clasificacion = "Desaprobado"
elif nota >= 11 and nota <= 13:
    clasificacion = "Regular"
elif nota >= 14 and nota <= 17:
    clasificacion = "Bueno"
elif nota >= 18 and nota <= 20:
    clasificacion = "Excelente"

print("Clasificacion:" + clasificacion)

if nota >= 14 and nota % 2 == 0:
    print("Buen desempeño con nota par")

if nota % 2 != 0 or nota < 11:
    print("Necesita reforzar")

raizC = nota ** 0.5
potenciaC = nota ** 3

print("Raiz cuadrada: " + str(raizC))
print("Potencia al cubo: " + str(potenciaC))
