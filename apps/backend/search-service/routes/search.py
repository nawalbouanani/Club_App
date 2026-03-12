from fastapi import APIRouter, HTTPException
from services.tmdb import search_movie, search_book

router = APIRouter()

@router.get("/search")
def search_endpoint(query: str, type: str):
    if type == "Movie":
        return search_movie(query) 
    if type == "Book":
        return search_book(query)
    else:
        raise HTTPException(status_code=400, detail="Tipo inválido")
    
    
