Algoritmo ConversorMonedas
	
	Definir quetzales Como Real
	Definir dolar, euro, pesoMex, yen, libra Como Real
	
	Escribir "Ingrese la cantidad en quetzales (GTQ):"
	Leer quetzales
	
	dolar <- quetzales * 0.13
	euro <- quetzales * 0.11
	pesoMex <- quetzales * 2.45
	yen <- quetzales * 19.30
	libra <- quetzales * 0.09
	
	Escribir ""
	Escribir "Equivalencias:"
	Escribir "Dolar estadounidense: ", dolar
	Escribir "Euro: ", euro
	Escribir "Peso mexicano: ", pesoMex
	Escribir "Yen japones: ", yen
	Escribir "Libra esterlina: ", libra
	
FinAlgoritmo