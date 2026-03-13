from fastapi import APIRouter, HTTPException
from application.search_use_case import execute

router = APIRouter()

@router.get("/search")
def search_endpoint(query: str, type: str):
    try:
        results = execute(query, type)
        return {"results": results}
    except ValueError as e:
        raise HTTPException(status_code=400, detail=str(e))