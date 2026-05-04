import asyncio
import bcrypt
from motor.motor_asyncio import AsyncIOMotorClient

def get_password_hash(password: str) -> str:
    # Truncate password string before encode to bypass bcrypt 72 byte limit check
    passwd = password[:71]
    return bcrypt.hashpw(passwd.encode('utf-8'), bcrypt.gensalt()).decode('utf-8')

async def fix_passwords():
    client = AsyncIOMotorClient("mongodb://localhost:27017/sih_safety_system")
    db = client.get_default_database()
    
    print("Fixing admin passwords...")
    cursor = db.users.find({}, {"_id": 1, "username": 1})
    
    async for user in cursor:
        base_password = user['username'] + "123"
        
        if user['username'] == "superadmin":
            base_password = "admin123"
        elif user['username'] == 'gm':
            base_password = "gm123"
        elif user['username'] == 'aso':
            base_password = "aso123"
        elif "shift" in user['username']:
            base_password = "shift123"
        elif "manager" in user['username']:
            base_password = "manager123"
        elif "safety" in user['username']:
            base_password = "safety123"
            
        new_hash = get_password_hash(base_password)
        await db.users.update_one({"_id": user['_id']}, {"$set": {"password_hash": new_hash}})
        print(f"Updated hash for {user['username']}")

    print("Fixing worker passwords...")
    cursor = db.workers.find({}, {"_id": 1})
    worker_hash = get_password_hash("worker123")
    async for worker in cursor:
        await db.workers.update_one({"_id": worker['_id']}, {"$set": {"password_hash": worker_hash}})
        
    print("All passwords updated to be compatible with passlib!")

if __name__ == "__main__":
    asyncio.run(fix_passwords())
