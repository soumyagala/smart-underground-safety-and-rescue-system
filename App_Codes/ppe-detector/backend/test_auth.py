import asyncio
from database import get_database, connect_to_mongodb, close_mongodb_connection
from auth import verify_password
import sys

async def test_auth(username, password):
    out = []
    await connect_to_mongodb()
    db = get_database()
    
    user = await db.users.find_one({"username": username})
    if not user:
        out.append(f"User {username} not found")
        await close_mongodb_connection()
        return "\n".join(out)
        
    out.append(f"User found: {user['username']}")
    out.append(f"Hash in DB: {user['password_hash']}")
    
    try:
        is_valid = verify_password(password, user['password_hash'])
        out.append(f"Password '{password}' is valid: {is_valid}")
    except Exception as e:
        out.append(f"Error during verify: {e}")
        
    await close_mongodb_connection()
    return "\n".join(out)

if __name__ == "__main__":
    if len(sys.argv) > 2:
        result = asyncio.run(test_auth(sys.argv[1], sys.argv[2]))
    else:
        result = asyncio.run(test_auth("superadmin", "admin123"))
    with open("test_output2.txt", "w", encoding="utf-8") as f:
        f.write(result)
