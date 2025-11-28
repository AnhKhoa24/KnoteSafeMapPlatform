import os
from ai_edge_litert.interpreter import Interpreter
import numpy as np
from PIL import Image

class TFLiteModel:
    def __init__(self, model_name="vgg16_v004.tflite"):
        model_path = os.path.join("models", model_name)
        self.interpreter = Interpreter(model_path=model_path)
        self.interpreter.allocate_tensors()
        self.input_details = self.interpreter.get_input_details()
        self.output_details = self.interpreter.get_output_details()
        self.input_shape = self.input_details[0]['shape']

    def predict(self, image: Image.Image):
        img = image.resize((self.input_shape[2], self.input_shape[1]))
        img = np.array(img, dtype=np.float32) / 255.0
        img = np.expand_dims(img, 0).astype(np.float32)

        self.interpreter.set_tensor(self.input_details[0]['index'], img)
        self.interpreter.invoke()
        return self.interpreter.get_tensor(self.output_details[0]['index'])[0]
