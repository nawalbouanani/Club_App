from fastapi import FastAPI
from dotenv import load_dotenv
from routes import search

load_dotenv()
app = FastAPI()
app.include_router(search.router)