Algoritmo AgendaTelefonica
	
    Definir nombres Como Caracter
    Definir telefonos Como Caracter
    Definir i, posicion Como Entero
	
    Dimension nombres[10]
    Dimension telefonos[10]
	
    Escribir "===== AGENDA TELEFONICA ====="
	
    Para i <- 0 Hasta 9 Hacer
        Escribir ""
        Escribir "Persona ", i + 1
        Escribir "Ingrese el nombre:"
        Leer nombres[i]
		
        Escribir "Ingrese el numero de telefono:"
        Leer telefonos[i]
    FinPara
	
    Escribir ""
    Escribir "Ingrese la posicion que desea consultar (1-10):"
    Leer posicion
	
    Si posicion >= 1 Y posicion <= 10 Entonces
        Escribir ""
        Escribir "Datos almacenados en la posicion ", posicion
        Escribir "Nombre: ", nombres[posicion - 1]
        Escribir "Telefono: ", telefonos[posicion - 1]
    SiNo
        Escribir "Posicion invalida."
    FinSi
	
FinAlgoritmo