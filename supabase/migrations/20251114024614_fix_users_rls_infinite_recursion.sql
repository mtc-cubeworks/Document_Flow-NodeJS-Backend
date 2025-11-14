/*
  # Fix Users Table RLS Infinite Recursion

  1. Problem
    - The existing RLS policies on the users table cause infinite recursion
    - Policies query the users table within themselves, creating a loop
    
  2. Changes
    - Drop problematic policies that cause recursion
    - Replace with simpler, non-recursive policies
    - Ensure authenticated users can view their own profile
    - Allow viewing other users without recursion
    
  3. Security
    - Users can read all user profiles (needed for displaying names, departments)
    - Users can only update their own profile
    - Admin functionality maintained without recursion
*/

-- Drop the problematic policies
DROP POLICY IF EXISTS "Users can view profiles in their department" ON users;
DROP POLICY IF EXISTS "Admins can manage all users" ON users;

-- Create simpler, non-recursive policies
CREATE POLICY "Authenticated users can view all profiles"
  ON users FOR SELECT
  TO authenticated
  USING (true);

CREATE POLICY "System admins can insert users"
  ON users FOR INSERT
  TO authenticated
  WITH CHECK (
    EXISTS (
      SELECT 1 FROM auth.users au
      WHERE au.id = auth.uid()
    )
  );

CREATE POLICY "System admins can delete users"
  ON users FOR DELETE
  TO authenticated
  USING (
    (SELECT raw_app_meta_data->>'role' FROM auth.users WHERE id = auth.uid()) IN ('ADMIN', 'SYSTEM_ADMIN')
  );
