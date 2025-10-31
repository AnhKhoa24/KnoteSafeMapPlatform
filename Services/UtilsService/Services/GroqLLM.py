from groq import Groq
import os
from dotenv import load_dotenv

load_dotenv()
GROQ_APIKEY = os.getenv("GROQ_APIKEY")
GROQ_MODEL = os.getenv("GROQ_MODEL")


client = Groq(
    api_key=GROQ_APIKEY,
)

def generate_weather_summary(weather_data: dict) -> str:
    prompt = f"""
    Bạn là trợ lý thông minh chuyên tóm tắt thời tiết cho người dùng tại Việt Nam. 
    Hãy viết 2-3 câu ngắn gọn (tối đa 300 ký tự) để mô tả thời tiết hiện tại và đưa ra lời khuyên hoặc cảnh báo ngắn nếu cần. 
    Dữ liệu thời tiết như sau:

    {weather_data}
    """

    chat_completion = client.chat.completions.create(
        messages=[
            {
                "role": "user",
                "content": prompt.strip(),
            }
        ],
        model=GROQ_MODEL,
    )

    return chat_completion.choices[0].message.content.strip()

