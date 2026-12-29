# If your getting 'ModuleNotFoundError" errots navigate to the Servers/IkeaHubMicroservice directory 
# then run the command below in your terminal to install the required packages
# pip install -r requirements.txt
# 
# Use F5 (Debug) or Ctrl + F5 (Run) to run the script.

import dirigera
from flask import Flask
from flask import request, jsonify

print("Running Ikea Hub Microservice")

hub_ip = "YOUR_HUB_IP"  # Replace with your hub's IP address
hub_token = "YOUR_HUB_TOKEN"  # Replace with your hub's token

# Connect to the hub
# TODO: Check for connection errors and handle them appropriately
dirigera_hub = dirigera.Hub(
    token=hub_token,
    ip_address=hub_ip
)

# Create our web server
app = Flask(__name__)

# Define our API endpoints

#Turn light off
# @app.route('/api/turn_off_lights', methods=['POST'])
# def turn_off_lights():
#     try: 
#         outlet = dirigera_hub.get_outlet_by_id(id_="cbe1ecf8-db08-4b49-b112-196044d7370f_1") 
#         outlet.set_on(outlet_on=False)
#         return "Light turned on"
#     except Exception as exception:
#         return str(exception)

#Turn light on
# @app.route('/api/turn_on_light', methods=['POST'])
# def turn_on_lights():
#     try: 
#         outlet = dirigera_hub.get_outlet_by_id(id_="cbe1ecf8-db08-4b49-b112-196044d7370f_1") 
#         outlet.set_on(outlet_on=True)
#         return "Light turned on"
#     except Exception as exception:
#         return str(exception)

#Filter by which outlet is chosen

#Turn light off based on outlet id
@app.route('/api/turn_off_lights', methods=['POST'])
def turn_off_lights():
    outlet_id = request.args.get('outlet_id')

    try: 
        outlet = dirigera_hub.get_outlet_by_id(id_=outlet_id) 
        outlet.set_on(outlet_on=False)
        return "Light turned on"
    except Exception as exception:
        return str(exception)

#Turn light on based on outlet id
@app.route('/api/turn_on_light', methods=['POST'])
def turn_on_lights():
    outlet_id = request.args.get('outlet_id')
    try: 
        outlet = dirigera_hub.get_outlet_by_id(id_=outlet_id) 
        outlet.set_on(outlet_on=True)
        return "Light turned on"
    except Exception as exception:
        return str(exception)


# Get all the rooms and their devices
@app.route('/api/get_all_outlets', methods=['GET'])
def get_all_outlets():
    try: 
        room_devices = []
        all_outlets = dirigera_hub.get_outlets()

        for outlet in all_outlets:
            outlet_data = {
                "id" : outlet.id,
                "room_name" : outlet.room.name,
                "type" : outlet.device_type,
                "status" : outlet.attributes.is_on
            }
            room_devices.append(outlet_data)
                
        return jsonify(room_devices), 200
    
    except Exception as exception:
        return str(exception)

#Get sensor battery
@app.route('/api/all_sensors_battery', methods=['GET'])
def all_sensor_battery():
    try: 
        open_close_sensors = dirigera_hub.get_open_close_sensors()
        sensors = []

        for sensor in open_close_sensors:
            sensor_data = {
                "id": sensor.id,
                "battery": sensor.attributes.battery_percentage
            }
            sensors.append(sensor_data)
                
        return jsonify({"sensors": sensors}), 200
    
    except Exception as exception:
        return str(exception)
    
#Get all sensors
@app.route('/api/get_all_sensors', methods=['GET'])
def get_all_sensors():
    try: 
       all_sensors = []
       open_close_sensors = dirigera_hub.get_open_close_sensors()

       for sensor in open_close_sensors:
            sensor_data = {
                "id" : sensor.id,
                "room_name" : sensor.room.name,
                "type" : sensor.device_type,
                "status" : sensor.attributes.is_open
            }
            all_sensors.append(sensor_data)
       return jsonify(all_sensors), 200
    
    except Exception as exception:
        return str(exception)

# Start our web server
if __name__ == '__main__':
    app.run(port=5671)  
