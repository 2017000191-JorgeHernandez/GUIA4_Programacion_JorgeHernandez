Algoritmo SignoZodiacal
	Definir dia,mes Como Entero
	Definir signo,horoscopo Como Caracter
	Escribir '===================================='
	Escribir '     SIGNO ZODIACAL Y HOROSCOPO'
	Escribir '===================================='
	Escribir 'Ingrese el mes de nacimiento (1-12): '
	Leer mes
	Escribir 'Ingrese el dia de nacimiento: '
	Leer dia
	Si (mes=3 Y dia>=21) O (mes=4 Y dia<=19) Entonces
		signo <- 'Aries'
		horoscopo <- 'Hoy tendras mucha energia para cumplir tus metas.'
	SiNo
		Si (mes=4 Y dia>=20) O (mes=5 Y dia<=20) Entonces
			signo <- 'Tauro'
			horoscopo <- 'La paciencia sera tu mejor aliada.'
		SiNo
			Si (mes=5 Y dia>=21) O (mes=6 Y dia<=20) Entonces
				signo <- 'Geminis'
				horoscopo <- 'Recibiras buenas noticias muy pronto.'
			SiNo
				Si (mes=6 Y dia>=21) O (mes=7 Y dia<=22) Entonces
					signo <- 'Cancer'
					horoscopo <- 'Es un buen momento para compartir con tu familia.'
				SiNo
					Si (mes=7 Y dia>=23) O (mes=8 Y dia<=22) Entonces
						signo <- 'Leo'
						horoscopo <- 'Tu liderazgo sera reconocido.'
					SiNo
						Si (mes=8 Y dia>=23) O (mes=9 Y dia<=22) Entonces
							signo <- 'Virgo'
							horoscopo <- 'Organiza tus ideas antes de actuar.'
						SiNo
							Si (mes=9 Y dia>=23) O (mes=10 Y dia<=22) Entonces
								signo <- 'Libra'
								horoscopo <- 'Encontraras equilibrio en tus decisiones.'
							SiNo
								Si (mes=10 Y dia>=23) O (mes=11 Y dia<=21) Entonces
									signo <- 'Escorpio'
									horoscopo <- 'Confia en tu intuicion.'
								SiNo
									Si (mes=11 Y dia>=22) O (mes=12 Y dia<=21) Entonces
										signo <- 'Sagitario'
										horoscopo <- 'Se aproxima una nueva aventura.'
									SiNo
										Si (mes=12 Y dia>=22) O (mes=1 Y dia<=19) Entonces
											signo <- 'Capricornio'
											horoscopo <- 'El esfuerzo traera recompensas.'
										SiNo
											Si (mes=1 Y dia>=20) O (mes=2 Y dia<=18) Entonces
												signo <- 'Acuario'
												horoscopo <- 'Una buena oportunidad llegara pronto.'
											SiNo
												Si (mes=2 Y dia>=19) O (mes=3 Y dia<=20) Entonces
													signo <- 'Piscis'
													horoscopo <- 'Escucha tus emociones antes de decidir.'
												FinSi
											FinSi
										FinSi
									FinSi
								FinSi
							FinSi
						FinSi
					FinSi
				FinSi
			FinSi
		FinSi
	FinSi
	Escribir ''
	Escribir 'Tu signo zodiacal es: ',signo
	Escribir 'Horoscopo:'
	Escribir horoscopo
FinAlgoritmo
