
import re


cadenas = [
    "1.23e-10",
    "192.168.1.1",
    "correo@example.com",
    "hola_mundo",
    "3E+5"
]


regex_cientifica = r'^[+-]?\d+(\.\d+)?[eE][+-]?\d+$'
regex_ip = r'^((25[0-5]|2[0-4]\d|[01]?\d\d?)\.){3}(25[0-5]|2[0-4]\d|[01]?\d\d?)$'
regex_correo = r'^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$'

resultados = []

for c in cadenas:
    if(re.match(regex_cientifica, c)):
        resultados.append(f"{c} => Notacion Cienfica válida")
    elif(re.match(regex_ip, c)):
        resultados.append(f"{c} => Dirección Ip válida")
    elif(re.match(regex_correo, c)):
        resultados.append(f"{c} => Correo electronico válido")
    else:
        resultados.append(f"{c} => No coincide ningun patro")

for r in resultados:
    print(r)
    

