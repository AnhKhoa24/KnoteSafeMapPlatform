
import requests
import pandas as pd
import matplotlib.pyplot as plt
from datetime import datetime, timedelta

# --- Thông tin vị trí (toạ độ của bạn) ---
lon = 105.9222518
lat = 10.6302523

# --- Gọi API ---
url = f"http://www.7timer.info/bin/api.pl?lon={lon}&lat={lat}&product=astro&output=json"
res = requests.get(url)
data = res.json()

# --- Lấy dữ liệu chính ---
init_time = datetime.strptime(data["init"], "%Y%m%d%H")
rows = data["dataseries"]

# --- Chuyển thành DataFrame ---
df = pd.DataFrame(rows)

# Tính thời gian thực từ timepoint (giờ sau init)
df["datetime"] = [init_time + timedelta(hours=t) for t in df["timepoint"]]

# Đổi tên cột cho dễ hiểu
df.rename(columns={
    "temp2m": "Temp (°C)",
    "rh2m": "Humidity (%)",
    "cloudcover": "Cloud Cover",
    "seeing": "Seeing (atm)",
    "transparency": "Transparency (atm)",
    "prec_type": "Precipitation"
}, inplace=True)

# --- Hiển thị dữ liệu cơ bản ---
print("\n=== THÔNG TIN DỰ BÁO THỜI TIẾT (7Timer - ASTRO) ===")
print(f"Thời điểm bắt đầu dự báo: {init_time} UTC")
print(f"Tổng số mốc dự báo: {len(df)}\n")

print(df[["datetime", "Temp (°C)", "Humidity (%)", "Cloud Cover", 
          "Precipitation"]].head(10).to_string(index=False))

# --- Vẽ biểu đồ nhiệt độ và độ ẩm ---
plt.figure(figsize=(10,5))
plt.plot(df["datetime"], df["Temp (°C)"], label="Nhiệt độ (°C)", marker='o')
plt.plot(df["datetime"], df["Humidity (%)"], label="Độ ẩm (%)", marker='x')
plt.title("Dự báo nhiệt độ và độ ẩm (7Timer - ASTRO)")
plt.xlabel("Thời gian")
plt.ylabel("Giá trị")
plt.grid(True)
plt.legend()
plt.tight_layout()
plt.show()
