import httpx
import os

def search_movie(query: str):
    url = f"https://api.themoviedb.org/3/search/movie?query={query}&include_adult=true&language=es&page=1"

    headers = {
        "accept": "application/json",
        "Authorization": f"Bearer {os.getenv('TMDB_API_KEY')}"
    }

    response=httpx.get(url, headers=headers)

    return response.json() 

def search_book(query: str):
    url = f"https://www.googleapis.com/books/v1/volumes?q={query}"

    headers = {
        "accept": "application/json",
    }

    response=httpx.get(url, headers=headers)

    return response.json() 



