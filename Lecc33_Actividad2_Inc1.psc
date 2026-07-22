Algoritmo InvertirFrase
	
    Definir frase, invertida, letra Como Caracter
    Definir i Como Entero
	
    Escribir "Ingrese una frase:"
    Leer frase
	
    invertida <- ""
	
    Para i <- Longitud(frase) Hasta 1 Con Paso -1 Hacer
        letra <- Subcadena(frase, i, i)
        invertida <- invertida + letra
    FinPara
	
    Escribir ""
    Escribir "Frase invertida:"
    Escribir invertida
	
FinAlgoritmo