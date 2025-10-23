import requests

def download_image_to_memory(url: str):
    try:
        resp = requests.get(url, timeout=10)
        resp.raise_for_status()
        return resp.content
    except Exception as e:
        print(f"Lỗi tải ảnh: {url} - {e}")
        return None

# download_image_to_memory("http://192.168.171.1:9080/getanh/?id=5a825ded5058170011f6ead7.jpg")
