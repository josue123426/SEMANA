precio = float(input("Ingrese el precio del producto: "))

print("\nCodigos de descuento:")
print("1 = Estudiante (10% de descuento)")
print("2 = Empleado (15% de descuento)")
print("3 = Cliente frecuente (20% de descuento)")

codigoD = int(input("\nIngrese el codigo de descuento: "))

descuento = 0.0
descuentoA = 0.0

if codigoD == 1:
    descuento = precio * 0.10
elif codigoD == 2:
    descuento = precio * 0.15
elif codigoD == 3:
    descuento = precio * 0.20
else:
    print("Codigo de descuento no valido. No se aplicara descuento.")
    descuento = 0

if precio > 500:
    descuentoA = precio * 0.05
    print("Descuento del 5% por compra mayor a 500")

precioF = precio - descuento - descuentoA

print("\n--- RESULTADO ---")
print("Precio original:", precio)
print("Descuento aplicado:", descuento)
print("Descuento adicional:", descuentoA)
print("Precio final:", precioF)
