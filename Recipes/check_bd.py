import sqlite3

conn = sqlite3.connect("recipes.db")

print("Усі рецепти:")

for row in conn.execute("SELECT Id, Name FROM Recipes"):
    print(row)

print("\nКількість рецептів:")
print(conn.execute("SELECT COUNT(*) FROM Recipes").fetchone()[0])

print("\nІндекси:")
for row in conn.execute("PRAGMA index_list(Recipes)"):
    print(row)

conn.close()