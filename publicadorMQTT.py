import paho.mqtt.client as mqtt
import json
import random
import time

broker="10.110.18.11"
porta=1883
topic="aula/mqtt"

#==================================================== CLIENTE MQTT =================================================================
cliente = mqtt.Client()

cliente.connect(broker,porta,60)

contador = 0

#==================================================== CINFORMAÇÕES AO USUÁRIO ========================================================

print("Enviando informação")
print("pressione CTRL+C para encerrar.\n")

#==================================================== LOOP PRINCIPAL ================================================================

try:
    while True:

        contador += 1

        temperatura = random.randint(20,35)
        dados={
            "contado    r":contador,
            "temperatura":temperatura
        }
        mensagem=json.dumps(dados)

        cliente.publish(topic,mensagem)

        print(f"Mensagem enviada: {mensagem}")

        time.sleep(2)





#==================================================== TRATAMENTO DE ENCERRAMENTO ================================================================
except KeyboardInterrupt:
    print("\nPrograma encerrado pelo usuário.")

cliente.disconnect()