import requests
from datetime import datetime

API_KEY = "openuv-4i14ixrmhps29oc-io"
LAT = 10.762622
LNG = 106.660172

url = f"https://api.openuv.io/api/v1/uv?lat={LAT}&lng={LNG}"
headers = {"x-access-token": API_KEY}

response = requests.get(url, headers=headers)
data = response.json().get("result", {})

# --- Nhóm UV ---
print("🌞 UV Info:")
print(f"UV hiện tại: {data.get('uv')}")
print(f"UV tối đa hôm nay: {data.get('uv_max')} vào {data.get('uv_max_time')}")
print(f"Ozone: {data.get('ozone')} DU")

# Thời gian an toàn cho da
print("⏱️ Thời gian an toàn cho các loại da (phút):")
safe = data.get("safe_exposure_time", {})
for i in range(1,7):
    print(f"  Loại da {i}: {safe.get(f'st{i}')} phút")

# --- Nhóm Sun Times ---
sun_times = data.get("sun_info", {}).get("sun_times", {})
print("\n🌅 Sun Times:")
for key, value in sun_times.items():
    if value:
        dt = datetime.fromisoformat(value.replace("Z","+00:00"))
        print(f"{key}: {dt.strftime('%H:%M')}")

# --- Sun Position ---
sun_pos = data.get("sun_info", {}).get("sun_position", {})
print("\n☀️ Sun Position:")
print(f"Azimuth (rad): {sun_pos.get('azimuth')}")
print(f"Altitude (rad): {sun_pos.get('altitude')}")
