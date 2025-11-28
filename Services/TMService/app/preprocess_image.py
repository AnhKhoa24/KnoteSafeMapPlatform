import cv2
import numpy as np

def preprocess_image_bytes(file_bytes: bytes, target_size=224):
    
    nparr = np.frombuffer(file_bytes, np.uint8)
    img = cv2.imdecode(nparr, cv2.IMREAD_COLOR)

    if img is None:
        raise ValueError("Không đọc được ảnh")

    h, w = img.shape[:2]
    scale = target_size / max(w, h)
    new_w, new_h = int(w * scale), int(h * scale)

    resized = cv2.resize(img, (new_w, new_h), interpolation=cv2.INTER_AREA)

    pad_img = np.full((target_size, target_size, 3), 0, dtype=np.uint8)

    x_offset = (target_size - new_w) // 2
    y_offset = (target_size - new_h) // 2
    pad_img[y_offset:y_offset+new_h, x_offset:x_offset+new_w] = resized

    return pad_img
