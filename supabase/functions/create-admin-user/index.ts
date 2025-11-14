import { createClient } from 'npm:@supabase/supabase-js@2';

const corsHeaders = {
  'Access-Control-Allow-Origin': '*',
  'Access-Control-Allow-Methods': 'GET, POST, PUT, DELETE, OPTIONS',
  'Access-Control-Allow-Headers': 'Content-Type, Authorization, X-Client-Info, Apikey',
};

Deno.serve(async (req: Request) => {
  if (req.method === 'OPTIONS') {
    return new Response(null, {
      status: 200,
      headers: corsHeaders,
    });
  }

  try {
    const supabaseUrl = Deno.env.get('SUPABASE_URL')!;
    const supabaseServiceKey = Deno.env.get('SUPABASE_SERVICE_ROLE_KEY')!;
    
    const supabase = createClient(supabaseUrl, supabaseServiceKey, {
      auth: {
        autoRefreshToken: false,
        persistSession: false,
      },
    });

    const { data: authData, error: authError } = await supabase.auth.admin.createUser({
      email: 'admin@df.com',
      password: '1qaz2wsx',
      email_confirm: true,
    });

    if (authError) throw authError;
    if (!authData.user) throw new Error('User creation failed');

    const { error: profileError } = await supabase.from('users').insert([
      {
        id: authData.user.id,
        employee_id: 'ADMIN001',
        first_name: 'System',
        last_name: 'Administrator',
        email: 'admin@df.com',
        department_id: 'd1111111-1111-1111-1111-111111111111',
        position: 'System Administrator',
        role: 'SYSTEM_ADMIN',
        is_active: true,
      },
    ]);

    if (profileError) throw profileError;

    await supabase.from('approvers').insert([
      {
        user_id: authData.user.id,
        level: 1,
        approval_limit: 999999999.99,
        can_approve_requisitions: true,
        can_approve_payments: true,
      },
    ]);

    return new Response(
      JSON.stringify({
        success: true,
        message: 'Admin user created successfully',
        email: 'admin@df.com',
      }),
      {
        headers: {
          ...corsHeaders,
          'Content-Type': 'application/json',
        },
      }
    );
  } catch (error) {
    return new Response(
      JSON.stringify({
        success: false,
        error: error.message,
      }),
      {
        status: 400,
        headers: {
          ...corsHeaders,
          'Content-Type': 'application/json',
        },
      }
    );
  }
});