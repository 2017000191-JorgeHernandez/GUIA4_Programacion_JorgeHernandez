Algoritmo CambioTienda
	
	Definir precio, pago, cambio Como Entero
	Definir b200, b100, b50, b20, monedas Como Entero
	
	Escribir "Ingrese el precio del producto:"
	Leer precio
	
	Escribir "Ingrese el billete con el que pago el cliente:"
	Leer pago
	
	Si pago < precio Entonces
		Escribir "El dinero no es suficiente."
	SiNo
		
		cambio <- pago - precio
		
		b200 <- Trunc(cambio / 200)
		cambio <- cambio MOD 200
		
		b100 <- Trunc(cambio / 100)
		cambio <- cambio MOD 100
		
		b50 <- Trunc(cambio / 50)
		cambio <- cambio MOD 50
		
		b20 <- Trunc(cambio / 20)
		cambio <- cambio MOD 20
		
		monedas <- cambio
		
		Escribir ""
		Escribir "Cambio total: ", pago - precio
		Escribir "Billetes de Q200: ", b200
		Escribir "Billetes de Q100: ", b100
		Escribir "Billetes de Q50: ", b50
		Escribir "Billetes de Q20: ", b20
		Escribir "Monedas: Q", monedas
		
	FinSi
	
FinAlgoritmo