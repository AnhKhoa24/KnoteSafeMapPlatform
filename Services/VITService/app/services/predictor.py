import torch
import numpy as np
from torchvision.models import vit_b_16
from app.utils.image_preprocess import preprocess_image_bytes

CLASS_LABELS = ['binhthuong', 'dongduc', 'ratdong', 'vangve']

class Predictor:
    def __init__(self, model_path: str):
        self.device = torch.device("cpu")

        self.model = vit_b_16(weights=None)
        self.model.heads.head = torch.nn.Linear(
            self.model.heads.head.in_features,
            len(CLASS_LABELS)
        )

        state = torch.load(model_path, map_location="cpu")
        self.model.load_state_dict(state)

        self.model.eval().to(self.device)

    def predict_image(self, image_bytes: bytes):
      img = preprocess_image_bytes(image_bytes, 224)

      img = img[:, :, ::-1]

      img = img.transpose(2, 0, 1).astype(np.float32) / 255.0

      mean = np.array([0.485, 0.456, 0.406], dtype=np.float32).reshape(3, 1, 1)
      std  = np.array([0.229, 0.224, 0.225], dtype=np.float32).reshape(3, 1, 1)

      img = (img - mean) / std

      x = torch.from_numpy(img).unsqueeze(0)  
      x = x.to(self.device)                   

      with torch.no_grad():
         logits = self.model(x)
         probs = torch.softmax(logits, dim=1)[0]

      idx = int(torch.argmax(probs))

      return {
         "prediction": CLASS_LABELS[idx],
         "confidence": float(probs[idx])
      }

