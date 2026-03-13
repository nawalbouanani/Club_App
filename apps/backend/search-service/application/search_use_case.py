from domain.media_item import MediaItem
from infrastructure.tmdb_repository import search_movies
from infrastructure.books_repository import search_books

def execute(query: str, type: str) -> list[MediaItem]:
    if type == "movie":
        return search_movies(query)
    elif type == "book":
        return search_books(query)
    else:
        raise ValueError(f"Tipo no soportado: {type}")