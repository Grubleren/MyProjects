{Spektral test af lineær kongruens generator, Knuth Vol. 2, s 98 }

program specTest(input,output);

const                          
  mspis    = 4611686018427387904q0;
  mspisinv = 1/4611686018427387904q0;
  
type
  matrix = array[1..8,1..8] of quadruple;
  string = varying[80] of char;
    
  bit  = 0..1;
  spfp = array[0..31] of bit;
  dpfp = array[0..63] of bit;
  qFrac = array[0..111] of bit;

  qBin = record case integer of
              0 : ( qad : quadruple );
              1 : ( bin : packed array[0..127] of bit )
         end;
  iBin = record case integer of
              0 : ( int : integer );
              1 : ( bin : packed array[0..31] of bit )
         end;
  
var
  Um, Vm : matrix;
  a,m : quadruple;
  h0,h1,p0,p1,r,s,q,u,v,sqrsum : quadruple;
  sqrSumjj, sumij : quadruple;
  i,j,k,c,t,tmax : integer;

function truncQuad(	    x	  : quadruple) : quadruple;
var
  e     : integer;
  f     : qFrac;
  i,j   : integer;
  y     : qBin;
  a     : iBin;
begin
  y.qad := x;
  
  a.int := 0;
  for i := 0 to 14 do a.bin[i] := y.bin[i];
  e := a.int - 16384;
 
  if e <= 0 then y.qad := 0
  else
  begin  
    for i := 0 to 6 do
      for j := 0 to 15 do
        f[16*i + j] := y.bin[(7-i)*16 + j];
    for i := 0 to (112 - e) do f[i] := 0;
    for i := 0 to 6 do
      for j := 0 to 15 do
        y.bin[(7-i)*16 + j] := f[16*i + j]
  end;

  if x < 0 then
    if y.qad <> x then
      y.qad := y.qad - 1;
  truncQuad := y.qad
end;


function modulo(x,y : quadruple) : quadruple;
var
  q : quadruple;

begin
  q := truncQuad(x/y);
  modulo := x - q*y
end;

function quotient(x,y : quadruple) : quadruple;
begin
  quotient := truncQuad(x/y)
end;
       
procedure random(var x : quadruple);
const        
  a = 1973312341q0;             
  c = 3210215970052008681q0;
begin
  x := modulo((a*x+c),mspis)
end;

function merit(vnSqr,m : quadruple; n : integer) : quadruple;
const
  pi = 4*arctan(1q0);
begin
  case n of
    2 :   merit := pi*vnSqr/m;
    3 :   merit := 4/3*pi*exp(3*ln(vnSqr)/2)/m;
    4 :   merit := 0.5*sqr(pi)*exp(4*ln(vnSqr)/2)/m;
    5 :   merit := 8/15*sqr(pi)*exp(5*ln(vnSqr)/2)/m;
    6 :   merit := 1/6*pi*sqr(pi)*exp(6*ln(vnSqr)/2)/m;
    7 :   merit := 16/105*sqr(pi)*exp(7*ln(vnSqr)/2)/m;
    8 :   merit := 1/24*pi*sqr(pi)*exp(8*ln(vnSqr)/2)/m
  otherwise
          merit := 0
  end
end;

procedure checkSize(x : quadruple; message : string);
begin
  if x <> 0 then
    if ln(abs(x))/ln(2q0) > 110 then
      writeln('Heltals overflow. ',message,'  ',ln(abs(x))/ln(2q0):10:2)
end;

procedure dumpMatrix( a : matrix; n : integer);
var
  i,j : integer;
begin
  for i := 1 to n do
  begin
    for j := 1 to n do
      write(a[i,j]:20:0);
    writeln
  end;
  writeln
end;


begin
  write('Indtast multiplikator, a  : '); readln(a);
  write('Indtast modulo, m         : '); readln(m);
  write('Indtast største t         : '); readln(tmax);
  r := a;  t := 2;
  


{ S1, Initialize }
  h0 := a;  h1 := m;  p0 := 1;  p1 := 0;  r := a;  s := 1 + sqr(a);
  checkSize(s,' S1, variabel s');
    
{ S2, Euclidian step }
  q := quotient(h1,h0);
  u := h1 - q*h0;
  v := p1 - q*p0;
  sqrSum := sqr(u) + sqr(v);
  i := 0;             
  while sqrSum < s do
  begin
    checkSize(sqrSum,' S2, variabel sqrSum');
    checkSize(q*h0,' S2, variabel q*h0.');
    checkSize(q*p0,' S2, variabel q*p0.');
    i := i + 1; {test tæller}
    s := sqrSum;  h1 := h0;  h0 := u;  p1 := p0;  p0 := v;
    q := quotient(h1,h0);
    u := h1 - q*h0;
    v := p1 - q*p0;
    sqrSum := sqr(u) + sqr(v)
  end;


  writeln(' v2² = ',s:20:0,'    µ',t:1,' = ',merit(s,m,t):10:2);

{S3, set up matrices }
  Um[1,1] := -h0;  Um[1,2] := p0;  Um[2,1] := -h1;  Um[2,2] := p1;
  if p1 > 0 then
  begin
    Vm[1,1] := -p1;  Vm[1,2] := -h1; Vm[2,1] := p0;   Vm[2,2] := h0
  end
  else
  begin
    Vm[1,1] := p1;   Vm[1,2] := h1;  Vm[2,1] := -p0;  Vm[2,2] := -h0
  end;

{S4, enlarge matrices }

  while t < tmax do
  begin
    t := t + 1;
    r := modulo(a*r,m);
    checkSize(a*r,'S4, variabel a*r.');
    
    Um[t,1] := -r;  Um[t,t] := 1;
    for i := 2 to (t-1) do
      Um[t,i] := 0;
    for i := 1 to (t-1) do
      Um[i,t] := 0;
      
    Vm[t,t] := m;
    for i := 1 to (t-1) do
      Vm[t,i] := 0;
    for i := 1 to (t-1) do
    begin
      q := truncQuad(r/m*Vm[i,1] + 0.5q0); 
      checkSize(Vm[i,1]*r,' S4, variabel Vm[i,1]*r');
      checkSize(q*m,' S4, variabel q*m');
      Vm[i,t] := Vm[i,1]*r - q*m;
      for j := 1 to t do
        Um[t,j] := Um[t,j] + q*Um[i,j]
    end;

    sqrSum := 0;
    for i := 1 to t do 
      sqrSum := sqrSum + sqr(Um[t,i]);
    if sqrSum < s then s := sqrSum;
    k := t; j := 1;

{S5, transform }                      
    repeat
      sqrSumjj := 0;
      for i := 1 to t do
        sqrSumjj := sqrSumjj + sqr(Vm[j,i]);
{      checkSize(sqrSumjj,' S5, variabel sqrSumjj.');}

      for i := 1 to t do
      begin
        if i <> j then
        begin
          sumij := 0;
          for c := 1 to t do
            sumij := sumij + Vm[i,c]*Vm[j,c];
{          checkSize(sumij,' S5, variabel sumij.');}

          if 2*abs(sumij) > sqrSumjj then
          begin
            q := truncQuad(sumij/sqrSumjj + 0.5q0);
            for c := 1 to t do
            begin
              checkSize(q*Vm[j,c],'S5, variabel q*Vm[j,c].');
              checkSize(q*Um[i,c],'S5, variabel q*Um[i,c].');
              Vm[i,c] := Vm[i,c] - q*Vm[j,c];
              Um[j,c] := Um[j,c] + q*Um[i,c];
              k := j
            end
          end
        end
      end;

{ S6, examine new bound }
      if k = j then
      begin
        sqrSum := 0;
        for i := 1 to t do
          sqrSum := sqrSum + sqr(Um[j,i]);
        if s > sqrSum then s := sqrSum
      end;

{ S7, advance j }
      if j = t then
        j := 1
      else 
        j := j + 1;
      
    until j = k;
 
    writeln(' v',t:1,'² = ',s:20:0,'    µ',t:1,' = ',merit(s,m,t):10:2);

  
  end
                 
  
end.
    
