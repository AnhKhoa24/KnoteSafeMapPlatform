import requests

# Token của bạn
TOKEN = "0c70e93834addb0cfa625bf97d407fa3f0434008"

# Truy vấn theo tên thành phố
# url = f"https://api.waqi.info/feed/ho-chi-minh/?token={TOKEN}"

lat, lon = 10.6302523, 105.9222518 # trung tâm HCM

url = f"https://api.waqi.info/feed/geo:{lat};{lon}/?token={TOKEN}"

response = requests.get(url)
data = response.json()

if data["status"] == "ok":
    city = data["data"]["city"]["name"]
    aqi = data["data"]["aqi"]
    dominentpol = data["data"].get("dominentpol", "N/A")
    print(f"📍 Thành phố: {city}")
    print(f"🌫️ Chỉ số AQI: {aqi}")
    print(f"☁️ Chất ô nhiễm chính: {dominentpol}")
else:
    print("Lỗi:", data.get("data"))
