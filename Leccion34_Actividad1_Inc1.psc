Algoritmo DecimalABinario
	
	Definir numero, residuo Como Entero
	Definir binario Como Caracter
	
	Escribir "Ingrese un numero decimal:"
	Leer numero
	
	binario <- ""
	
	Si numero = 0 Entonces
		binario <- "0"
	SiNo
		Mientras numero > 0 Hacer
			residuo <- numero MOD 2
			binario <- ConvertirATexto(residuo) + binario
			numero <- Trunc(numero / 2)
		FinMientras
	FinSi
	
	Escribir "Numero en binario: ", binario
	
FinAlgoritmo