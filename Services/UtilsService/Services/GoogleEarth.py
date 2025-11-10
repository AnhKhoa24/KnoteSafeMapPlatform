import ee
from google.oauth2 import service_account
from datetime import datetime, timedelta, timezone

# === Cấu hình Earth Engine ===
SA = "earthengine-sa@ang-anhkhoa.iam-gserviceaccount.com"
KEY = "ang-anhkhoa-d33953f3bc46.json"

credentials = ee.ServiceAccountCredentials(SA, KEY)
ee.Initialize(credentials)

# === Bộ lọc mây ===
def maskS2clouds(image):
    qa = image.select('QA60')
    cloudBitMask  = 1 << 10
    cirrusBitMask = 1 << 11
    mask = qa.bitwiseAnd(cloudBitMask).eq(0).And(qa.bitwiseAnd(cirrusBitMask).eq(0))
    return image.updateMask(mask)


# === Hàm chính ===
def get_best_s2_image(lat, lon, max_lookback_months=12, step_months=2, max_cloud=40):
    point = ee.Geometry.Point([lon, lat])
    today = datetime.now(timezone.utc)

    best_image = None
    best_collection = None

    for i in range(0, max_lookback_months, step_months):
        start = today - timedelta(days=(i + step_months) * 30)
        end   = today - timedelta(days=i * 30)

        collection = (
            ee.ImageCollection("COPERNICUS/S2_SR_HARMONIZED")
            .filterBounds(point)
            .filterDate(start.strftime("%Y-%m-%d"), end.strftime("%Y-%m-%d"))
            .filter(ee.Filter.lt("CLOUDY_PIXEL_PERCENTAGE", max_cloud))
            .map(maskS2clouds)
            .sort("system:time_start", False)  # newest first
        )

        size = collection.size().getInfo()
        if size == 0:
            continue

        candidate = collection.first()
        cloud_prop = candidate.get("CLOUDY_PIXEL_PERCENTAGE")
        if cloud_prop is None:
            continue

        cloud_stat = cloud_prop.getInfo()
        date_str = candidate.date().format("YYYY-MM-dd").getInfo()

        best_image = candidate
        best_collection = collection

        return {
            "status": "ok",
            "message": "Found clean image",
            "date": date_str,
            "cloud": cloud_stat,
            "start": start.strftime("%Y-%m-%d"),
            "end": end.strftime("%Y-%m-%d"),
            "thumbnail": candidate.getThumbURL({
                'region': point.buffer(600).bounds().getInfo()['coordinates'],
                'scale': 10,
                'bands': ['B4', 'B3', 'B2'],
                'min': 0,
                'max': 3000
            }),
            "metadata": candidate.getInfo().get('properties', {})
        }

    # Nếu không có ảnh “clean”, tạo mosaic
    if best_image is None:
        return {"status": "warning", "message": "No clean single image found"}

