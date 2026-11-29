# BUG-001: Cannot delete a word with a translation

Endpoint: DELETE /words/{id}
Severity: Major
Status: Fixed

Steps to reproduce:

1. Log in.
2. Create a word with a translation.
3. Get the created word by ID.
4. Try to delete the word.

Expected: 204 No Content. The word is deleted.

Actual: 500 Internal Server Error.

Cause: PostgreSQL foreign key violation (23503). Another word references the word being deleted.

Fix: Load and clear related translations before deleting the word in WordService.DeleteAsync().

Retest: Passed.

Test: CreateGetAndDeleteWord_ReturnsExpectedResults.
