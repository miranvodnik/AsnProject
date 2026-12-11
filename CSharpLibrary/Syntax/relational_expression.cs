//
//	This file was generated with ANGLR compiler
//
using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

using Anglr.Parser.Core;
using Anglr.Parser.SyntaxTree;
using Anglr.Parser.Walker;
namespace Csharp.Parser
{
	//
	// class associated with syntax rule relational-expression
	//

	[DataContract]
	public class	relational_expression : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule relational-expression
		public enum production_kind : ushort	// enumerated production(s) of syntax rule relational-expression
		{
			g_relational_expression_1 = 1,	// shift-expression

			g_relational_expression_2 = 2,	// relational-expression '<' shift-expression Left

			g_relational_expression_3 = 3,	// relational-expression '>' shift-expression Left

			g_relational_expression_4 = 4,	// relational-expression '<=' shift-expression Left

			g_relational_expression_5 = 5,	// relational-expression '>=' shift-expression Left

			g_relational_expression_6 = 6,	// relational-expression is type

			g_relational_expression_7 = 7,	// relational-expression is pattern

			g_relational_expression_8 = 8,	// relational-expression is null-literal

			g_relational_expression_9 = 9,	// relational-expression as type

		};
		#endregion
		#region production markers associated with the syntax rule relational-expression

		// markers associated with production: relational-expression -> shift-expression

		public enum production_marker_1 : ushort
		{
			m_shift_expression,
			final
		};

		// markers associated with production: relational-expression -> relational-expression '<' shift-expression Left

		public enum production_marker_2 : ushort
		{
			m_relational_expression,
			m_shift_expression,
			final
		};

		// markers associated with production: relational-expression -> relational-expression '>' shift-expression Left

		public enum production_marker_3 : ushort
		{
			m_relational_expression,
			m_shift_expression,
			final
		};

		// markers associated with production: relational-expression -> relational-expression '<=' shift-expression Left

		public enum production_marker_4 : ushort
		{
			m_relational_expression,
			m_shift_expression,
			final
		};

		// markers associated with production: relational-expression -> relational-expression '>=' shift-expression Left

		public enum production_marker_5 : ushort
		{
			m_relational_expression,
			m_shift_expression,
			final
		};

		// markers associated with production: relational-expression -> relational-expression is type

		public enum production_marker_6 : ushort
		{
			m_relational_expression,
			m_type,
			final
		};

		// markers associated with production: relational-expression -> relational-expression is pattern

		public enum production_marker_7 : ushort
		{
			m_relational_expression,
			m_pattern,
			final
		};

		// markers associated with production: relational-expression -> relational-expression is null-literal

		public enum production_marker_8 : ushort
		{
			m_relational_expression,
			final
		};

		// markers associated with production: relational-expression -> relational-expression as type

		public enum production_marker_9 : ushort
		{
			m_relational_expression,
			m_type,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule relational-expression

		// Constructor declaration(s) associated with production(s) of syntax rule relational-expression

		//
		// Constructor associated with the following production(s)
		// relational-expression -> shift-expression

		//

		public relational_expression (shift_expression p_shift_expression) : base ((uint) ProductionID._relational_expression_ID, (uint) production_kind.g_relational_expression_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_shift_expression = p_shift_expression;
		}

		//
		// Constructor associated with the following production(s)
		// relational-expression -> relational-expression '<' shift-expression Left

		// relational-expression -> relational-expression '>' shift-expression Left

		// relational-expression -> relational-expression '<=' shift-expression Left

		// relational-expression -> relational-expression '>=' shift-expression Left

		//

		public relational_expression (relational_expression p_relational_expression, SyntaxTreeToken p_token, shift_expression p_shift_expression, int kind) : base ((uint) ProductionID._relational_expression_ID, (uint) kind)
		{
			++g_counter;
			_init ();
			switch ((production_kind) this.kind)
			{
			case production_kind.g_relational_expression_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children[0] = m_relational_expression = p_relational_expression;
				children[1] = m_lt_op = p_token;
				children[2] = m_shift_expression = p_shift_expression;
				break;
			case production_kind.g_relational_expression_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children[0] = m_relational_expression = p_relational_expression;
				children[1] = m_gt_op = p_token;
				children[2] = m_shift_expression = p_shift_expression;
				break;
			case production_kind.g_relational_expression_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children[0] = m_relational_expression = p_relational_expression;
				children[1] = m_lteq_op = p_token;
				children[2] = m_shift_expression = p_shift_expression;
				break;
			case production_kind.g_relational_expression_5:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children[0] = m_relational_expression = p_relational_expression;
				children[1] = m_gteq_op = p_token;
				children[2] = m_shift_expression = p_shift_expression;
				break;
			default:
				{
					string[] args = new string[] { "relational_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		//
		// Constructor associated with the following production(s)
		// relational-expression -> relational-expression is type

		// relational-expression -> relational-expression as type

		//

		public relational_expression (relational_expression p_relational_expression, SyntaxTreeToken p_token, type p_type, int kind) : base ((uint) ProductionID._relational_expression_ID, (uint) kind)
		{
			++g_counter;
			_init ();
			switch ((production_kind) this.kind)
			{
			case production_kind.g_relational_expression_6:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children[0] = m_relational_expression = p_relational_expression;
				children[1] = m_is = p_token;
				children[2] = m_type = p_type;
				break;
			case production_kind.g_relational_expression_9:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children[0] = m_relational_expression = p_relational_expression;
				children[1] = m_as = p_token;
				children[2] = m_type = p_type;
				break;
			default:
				{
					string[] args = new string[] { "relational_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		//
		// Constructor associated with the following production(s)
		// relational-expression -> relational-expression is pattern

		//

		public relational_expression (relational_expression p_relational_expression, SyntaxTreeToken p_token, pattern p_pattern) : base ((uint) ProductionID._relational_expression_ID, (uint) production_kind.g_relational_expression_7)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_relational_expression = p_relational_expression;
			children[1] = m_is = p_token;
			children[2] = m_pattern = p_pattern;
		}

		//
		// Constructor associated with the following production(s)
		// relational-expression -> relational-expression is null-literal

		//

		public relational_expression (relational_expression p_relational_expression, SyntaxTreeToken p_token, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._relational_expression_ID, (uint) production_kind.g_relational_expression_8)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_relational_expression = p_relational_expression;
			children[1] = m_is = p_token;
			children[2] = m_null_literal = p_token_1;
		}

		public relational_expression () { }

		// Copy constructor

		public relational_expression (relational_expression p_relational_expression) : base (p_relational_expression.id, p_relational_expression.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_relational_expression.appInfo;
			switch ((production_kind) p_relational_expression.kind)
			{
				case production_kind.g_relational_expression_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_shift_expression = (p_relational_expression.m_shift_expression != null) ? new shift_expression (p_relational_expression.m_shift_expression) : null) != null) m_shift_expression.parent = this;
					break;
				case production_kind.g_relational_expression_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_relational_expression = (p_relational_expression.m_relational_expression != null) ? new relational_expression (p_relational_expression.m_relational_expression) : null) != null) m_relational_expression.parent = this;
					if ((children [1] = m_lt_op = (p_relational_expression.m_lt_op != null) ? new SyntaxTreeToken (p_relational_expression.m_lt_op) : null) != null) m_lt_op.parent = this;
					if ((children [2] = m_shift_expression = (p_relational_expression.m_shift_expression != null) ? new shift_expression (p_relational_expression.m_shift_expression) : null) != null) m_shift_expression.parent = this;
					break;
				case production_kind.g_relational_expression_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_relational_expression = (p_relational_expression.m_relational_expression != null) ? new relational_expression (p_relational_expression.m_relational_expression) : null) != null) m_relational_expression.parent = this;
					if ((children [1] = m_gt_op = (p_relational_expression.m_gt_op != null) ? new SyntaxTreeToken (p_relational_expression.m_gt_op) : null) != null) m_gt_op.parent = this;
					if ((children [2] = m_shift_expression = (p_relational_expression.m_shift_expression != null) ? new shift_expression (p_relational_expression.m_shift_expression) : null) != null) m_shift_expression.parent = this;
					break;
				case production_kind.g_relational_expression_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_relational_expression = (p_relational_expression.m_relational_expression != null) ? new relational_expression (p_relational_expression.m_relational_expression) : null) != null) m_relational_expression.parent = this;
					if ((children [1] = m_lteq_op = (p_relational_expression.m_lteq_op != null) ? new SyntaxTreeToken (p_relational_expression.m_lteq_op) : null) != null) m_lteq_op.parent = this;
					if ((children [2] = m_shift_expression = (p_relational_expression.m_shift_expression != null) ? new shift_expression (p_relational_expression.m_shift_expression) : null) != null) m_shift_expression.parent = this;
					break;
				case production_kind.g_relational_expression_5:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_relational_expression = (p_relational_expression.m_relational_expression != null) ? new relational_expression (p_relational_expression.m_relational_expression) : null) != null) m_relational_expression.parent = this;
					if ((children [1] = m_gteq_op = (p_relational_expression.m_gteq_op != null) ? new SyntaxTreeToken (p_relational_expression.m_gteq_op) : null) != null) m_gteq_op.parent = this;
					if ((children [2] = m_shift_expression = (p_relational_expression.m_shift_expression != null) ? new shift_expression (p_relational_expression.m_shift_expression) : null) != null) m_shift_expression.parent = this;
					break;
				case production_kind.g_relational_expression_6:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_relational_expression = (p_relational_expression.m_relational_expression != null) ? new relational_expression (p_relational_expression.m_relational_expression) : null) != null) m_relational_expression.parent = this;
					if ((children [1] = m_is = (p_relational_expression.m_is != null) ? new SyntaxTreeToken (p_relational_expression.m_is) : null) != null) m_is.parent = this;
					if ((children [2] = m_type = (p_relational_expression.m_type != null) ? new type (p_relational_expression.m_type) : null) != null) m_type.parent = this;
					break;
				case production_kind.g_relational_expression_9:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_relational_expression = (p_relational_expression.m_relational_expression != null) ? new relational_expression (p_relational_expression.m_relational_expression) : null) != null) m_relational_expression.parent = this;
					if ((children [1] = m_as = (p_relational_expression.m_as != null) ? new SyntaxTreeToken (p_relational_expression.m_as) : null) != null) m_as.parent = this;
					if ((children [2] = m_type = (p_relational_expression.m_type != null) ? new type (p_relational_expression.m_type) : null) != null) m_type.parent = this;
					break;
				case production_kind.g_relational_expression_7:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_relational_expression = (p_relational_expression.m_relational_expression != null) ? new relational_expression (p_relational_expression.m_relational_expression) : null) != null) m_relational_expression.parent = this;
					if ((children [1] = m_is = (p_relational_expression.m_is != null) ? new SyntaxTreeToken (p_relational_expression.m_is) : null) != null) m_is.parent = this;
					if ((children [2] = m_pattern = (p_relational_expression.m_pattern != null) ? new pattern (p_relational_expression.m_pattern) : null) != null) m_pattern.parent = this;
					break;
				case production_kind.g_relational_expression_8:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_relational_expression = (p_relational_expression.m_relational_expression != null) ? new relational_expression (p_relational_expression.m_relational_expression) : null) != null) m_relational_expression.parent = this;
					if ((children [1] = m_is = (p_relational_expression.m_is != null) ? new SyntaxTreeToken (p_relational_expression.m_is) : null) != null) m_is.parent = this;
					if ((children [2] = m_null_literal = (p_relational_expression.m_null_literal != null) ? new SyntaxTreeToken (p_relational_expression.m_null_literal) : null) != null) m_null_literal.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "relational_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new relational_expression (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_shift_expression?.Dispose ();
			m_relational_expression?.Dispose ();
			m_lt_op?.Dispose ();
			m_gt_op?.Dispose ();
			m_lteq_op?.Dispose ();
			m_gteq_op?.Dispose ();
			m_is?.Dispose ();
			m_type?.Dispose ();
			m_pattern?.Dispose ();
			m_null_literal?.Dispose ();
			m_as?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule relational-expression

		// Content changing function(s) associated with production(s) of syntax rule relational-expression

		//
		// Content changing function associated with following production(s)
		// relational-expression -> shift-expression

		//

		public void change(shift_expression p_shift_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_relational_expression_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_shift_expression = p_shift_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// relational-expression -> relational-expression '<' shift-expression Left

		// relational-expression -> relational-expression '>' shift-expression Left

		// relational-expression -> relational-expression '<=' shift-expression Left

		// relational-expression -> relational-expression '>=' shift-expression Left

		//

		public void change(relational_expression p_relational_expression, SyntaxTreeToken p_token, shift_expression p_shift_expression, int kind)
		{
			_init ();
			this.kind = (uint) kind;
			switch ((production_kind) this.kind)
			{
			case production_kind.g_relational_expression_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children [0] = m_relational_expression = p_relational_expression;
				children [1] = m_lt_op = p_token;
				children [2] = m_shift_expression = p_shift_expression;
				break;
			case production_kind.g_relational_expression_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children [0] = m_relational_expression = p_relational_expression;
				children [1] = m_gt_op = p_token;
				children [2] = m_shift_expression = p_shift_expression;
				break;
			case production_kind.g_relational_expression_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children [0] = m_relational_expression = p_relational_expression;
				children [1] = m_lteq_op = p_token;
				children [2] = m_shift_expression = p_shift_expression;
				break;
			case production_kind.g_relational_expression_5:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children [0] = m_relational_expression = p_relational_expression;
				children [1] = m_gteq_op = p_token;
				children [2] = m_shift_expression = p_shift_expression;
				break;
			default:
				{
					string[] args = new string[] { "relational_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// relational-expression -> relational-expression is type

		// relational-expression -> relational-expression as type

		//

		public void change(relational_expression p_relational_expression, SyntaxTreeToken p_token, type p_type, int kind)
		{
			_init ();
			this.kind = (uint) kind;
			switch ((production_kind) this.kind)
			{
			case production_kind.g_relational_expression_6:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children [0] = m_relational_expression = p_relational_expression;
				children [1] = m_is = p_token;
				children [2] = m_type = p_type;
				break;
			case production_kind.g_relational_expression_9:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children [0] = m_relational_expression = p_relational_expression;
				children [1] = m_as = p_token;
				children [2] = m_type = p_type;
				break;
			default:
				{
					string[] args = new string[] { "relational_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// relational-expression -> relational-expression is pattern

		//

		public void change(relational_expression p_relational_expression, SyntaxTreeToken p_token, pattern p_pattern)
		{
			_init ();
			this.kind = (uint) production_kind.g_relational_expression_7;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_relational_expression = p_relational_expression;
			children [1] = m_is = p_token;
			children [2] = m_pattern = p_pattern;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// relational-expression -> relational-expression is null-literal

		//

		public void change(relational_expression p_relational_expression, SyntaxTreeToken p_token, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_relational_expression_8;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_relational_expression = p_relational_expression;
			children [1] = m_is = p_token;
			children [2] = m_null_literal = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule relational-expression
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_shift_expression != null) && m_shift_expression.checkInclusion (element) ||
				(m_relational_expression != null) && m_relational_expression.checkInclusion (element) ||
				(m_lt_op != null) && m_lt_op.checkInclusion (element) ||
				(m_gt_op != null) && m_gt_op.checkInclusion (element) ||
				(m_lteq_op != null) && m_lteq_op.checkInclusion (element) ||
				(m_gteq_op != null) && m_gteq_op.checkInclusion (element) ||
				(m_is != null) && m_is.checkInclusion (element) ||
				(m_type != null) && m_type.checkInclusion (element) ||
				(m_pattern != null) && m_pattern.checkInclusion (element) ||
				(m_null_literal != null) && m_null_literal.checkInclusion (element) ||
				(m_as != null) && m_as.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule relational-expression

		//
		// emit production tree node associated with any production of syntax rule relational-expression
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_relational_expression_1:
					// emit syntax tree node associated with production
					// relational-expression: shift-expression

					s += m_shift_expression.Emit (depth - 1);
				break;
				case production_kind.g_relational_expression_2:
					// emit syntax tree node associated with production
					// relational-expression: relational-expression '<' shift-expression Left

					s += m_relational_expression.Emit (depth - 1);
					s += " ";
					s += m_lt_op.Emit (depth - 1);
					s += " ";
					s += m_shift_expression.Emit (depth - 1);
				break;
				case production_kind.g_relational_expression_3:
					// emit syntax tree node associated with production
					// relational-expression: relational-expression '>' shift-expression Left

					s += m_relational_expression.Emit (depth - 1);
					s += " ";
					s += m_gt_op.Emit (depth - 1);
					s += " ";
					s += m_shift_expression.Emit (depth - 1);
				break;
				case production_kind.g_relational_expression_4:
					// emit syntax tree node associated with production
					// relational-expression: relational-expression '<=' shift-expression Left

					s += m_relational_expression.Emit (depth - 1);
					s += " ";
					s += m_lteq_op.Emit (depth - 1);
					s += " ";
					s += m_shift_expression.Emit (depth - 1);
				break;
				case production_kind.g_relational_expression_5:
					// emit syntax tree node associated with production
					// relational-expression: relational-expression '>=' shift-expression Left

					s += m_relational_expression.Emit (depth - 1);
					s += " ";
					s += m_gteq_op.Emit (depth - 1);
					s += " ";
					s += m_shift_expression.Emit (depth - 1);
				break;
				case production_kind.g_relational_expression_6:
					// emit syntax tree node associated with production
					// relational-expression: relational-expression is type

					s += m_relational_expression.Emit (depth - 1);
					s += " ";
					s += m_is.Emit (depth - 1);
					s += " ";
					s += m_type.Emit (depth - 1);
				break;
				case production_kind.g_relational_expression_7:
					// emit syntax tree node associated with production
					// relational-expression: relational-expression is pattern

					s += m_relational_expression.Emit (depth - 1);
					s += " ";
					s += m_is.Emit (depth - 1);
					s += " ";
					s += m_pattern.Emit (depth - 1);
				break;
				case production_kind.g_relational_expression_8:
					// emit syntax tree node associated with production
					// relational-expression: relational-expression is null-literal

					s += m_relational_expression.Emit (depth - 1);
					s += " ";
					s += m_is.Emit (depth - 1);
					s += " ";
					s += m_null_literal.Emit (depth - 1);
				break;
				case production_kind.g_relational_expression_9:
					// emit syntax tree node associated with production
					// relational-expression: relational-expression as type

					s += m_relational_expression.Emit (depth - 1);
					s += " ";
					s += m_as.Emit (depth - 1);
					s += " ";
					s += m_type.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule relational-expression
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "relational_expression (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_relational_expression_1:
					// emit syntax tree node associated with production
					// relational-expression: shift-expression

					s += m_shift_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_relational_expression_2:
					// emit syntax tree node associated with production
					// relational-expression: relational-expression '<' shift-expression Left

					s += m_relational_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "lt_op";
					s += ' ';
					s += m_shift_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_relational_expression_3:
					// emit syntax tree node associated with production
					// relational-expression: relational-expression '>' shift-expression Left

					s += m_relational_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "gt_op";
					s += ' ';
					s += m_shift_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_relational_expression_4:
					// emit syntax tree node associated with production
					// relational-expression: relational-expression '<=' shift-expression Left

					s += m_relational_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "lteq_op";
					s += ' ';
					s += m_shift_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_relational_expression_5:
					// emit syntax tree node associated with production
					// relational-expression: relational-expression '>=' shift-expression Left

					s += m_relational_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "gteq_op";
					s += ' ';
					s += m_shift_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_relational_expression_6:
					// emit syntax tree node associated with production
					// relational-expression: relational-expression is type

					s += m_relational_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "is";
					s += ' ';
					s += m_type.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_relational_expression_7:
					// emit syntax tree node associated with production
					// relational-expression: relational-expression is pattern

					s += m_relational_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "is";
					s += ' ';
					s += m_pattern.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_relational_expression_8:
					// emit syntax tree node associated with production
					// relational-expression: relational-expression is null-literal

					s += m_relational_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "is";
					s += ' ';
					s += "null_literal";
				break;
				case production_kind.g_relational_expression_9:
					// emit syntax tree node associated with production
					// relational-expression: relational-expression as type

					s += m_relational_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "as";
					s += ' ';
					s += m_type.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule relational-expression

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule relational-expression with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			relational_expression.production_kind kind = (relational_expression.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case relational_expression.production_kind.g_relational_expression_1:
					// traverse syntax tree node associated with production
					// relational-expression: shift-expression

						m_shift_expression.Visit (visitor, appData);
				break;
				case relational_expression.production_kind.g_relational_expression_2:
					// traverse syntax tree node associated with production
					// relational-expression: relational-expression '<' shift-expression Left

						m_relational_expression.Visit (visitor, appData);
						m_lt_op.Visit (visitor, appData);
						m_shift_expression.Visit (visitor, appData);
				break;
				case relational_expression.production_kind.g_relational_expression_3:
					// traverse syntax tree node associated with production
					// relational-expression: relational-expression '>' shift-expression Left

						m_relational_expression.Visit (visitor, appData);
						m_gt_op.Visit (visitor, appData);
						m_shift_expression.Visit (visitor, appData);
				break;
				case relational_expression.production_kind.g_relational_expression_4:
					// traverse syntax tree node associated with production
					// relational-expression: relational-expression '<=' shift-expression Left

						m_relational_expression.Visit (visitor, appData);
						m_lteq_op.Visit (visitor, appData);
						m_shift_expression.Visit (visitor, appData);
				break;
				case relational_expression.production_kind.g_relational_expression_5:
					// traverse syntax tree node associated with production
					// relational-expression: relational-expression '>=' shift-expression Left

						m_relational_expression.Visit (visitor, appData);
						m_gteq_op.Visit (visitor, appData);
						m_shift_expression.Visit (visitor, appData);
				break;
				case relational_expression.production_kind.g_relational_expression_6:
					// traverse syntax tree node associated with production
					// relational-expression: relational-expression is type

						m_relational_expression.Visit (visitor, appData);
						m_is.Visit (visitor, appData);
						m_type.Visit (visitor, appData);
				break;
				case relational_expression.production_kind.g_relational_expression_7:
					// traverse syntax tree node associated with production
					// relational-expression: relational-expression is pattern

						m_relational_expression.Visit (visitor, appData);
						m_is.Visit (visitor, appData);
						m_pattern.Visit (visitor, appData);
				break;
				case relational_expression.production_kind.g_relational_expression_8:
					// traverse syntax tree node associated with production
					// relational-expression: relational-expression is null-literal

						m_relational_expression.Visit (visitor, appData);
						m_is.Visit (visitor, appData);
						m_null_literal.Visit (visitor, appData);
				break;
				case relational_expression.production_kind.g_relational_expression_9:
					// traverse syntax tree node associated with production
					// relational-expression: relational-expression as type

						m_relational_expression.Visit (visitor, appData);
						m_as.Visit (visitor, appData);
						m_type.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_shift_expression?.reparent (this);
			m_relational_expression?.reparent (this);
			m_lt_op?.reparent (this);
			m_gt_op?.reparent (this);
			m_lteq_op?.reparent (this);
			m_gteq_op?.reparent (this);
			m_is?.reparent (this);
			m_type?.reparent (this);
			m_pattern?.reparent (this);
			m_null_literal?.reparent (this);
			m_as?.reparent (this);
		}

		//
		// initialize object associated with syntax rule relational-expression
		//

		public void _init ()
		{
			m_shift_expression = null;
			m_relational_expression = null;
			m_lt_op = null;
			m_gt_op = null;
			m_lteq_op = null;
			m_gteq_op = null;
			m_is = null;
			m_type = null;
			m_pattern = null;
			m_null_literal = null;
			m_as = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule relational-expression

		// counter of all nodes associated with syntax rule relational-expression
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule relational-expression
		[DataMember (Name = "m_shift_expression")] public shift_expression m_shift_expression { get; private set; }
		[DataMember (Name = "m_relational_expression")] public relational_expression m_relational_expression { get; private set; }
		[DataMember (Name = "m_lt_op")] public SyntaxTreeToken m_lt_op { get; private set; }
		[DataMember (Name = "m_gt_op")] public SyntaxTreeToken m_gt_op { get; private set; }
		[DataMember (Name = "m_lteq_op")] public SyntaxTreeToken m_lteq_op { get; private set; }
		[DataMember (Name = "m_gteq_op")] public SyntaxTreeToken m_gteq_op { get; private set; }
		[DataMember (Name = "m_is")] public SyntaxTreeToken m_is { get; private set; }
		[DataMember (Name = "m_type")] public type m_type { get; private set; }
		[DataMember (Name = "m_pattern")] public pattern m_pattern { get; private set; }
		[DataMember (Name = "m_null_literal")] public SyntaxTreeToken m_null_literal { get; private set; }
		[DataMember (Name = "m_as")] public SyntaxTreeToken m_as { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule relational-expression

		// delegate function (callback) prototype associated with syntax rule relational-expression
		public delegate bool relational_expression_Callback (SyntaxTreeCallbackReason reason, relational_expression.production_kind kind, relational_expression p_relational_expression);

		// event associated with syntax rule relational-expression
		public event relational_expression_Callback relational_expression_Event;

		// event trigger associated with syntax rule relational-expression
		public bool Raise_relational_expression_Event (SyntaxTreeCallbackReason reason, relational_expression.production_kind kind, relational_expression p_relational_expression)
		{
			bool? status = relational_expression_Event?.Invoke (reason, kind, p_relational_expression);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule relational-expression
		//
		// traverse syntax tree node associated with any production of syntax rule relational-expression
		//

		public void Traverse (relational_expression p_relational_expression)
		{
			if (p_relational_expression.isLocked())
				return;
			p_relational_expression.dolock();
			relational_expression.production_kind kind = (relational_expression.production_kind) p_relational_expression.kind;
			p_relational_expression.turn_reset ();
			if (Raise_relational_expression_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_relational_expression))
			switch (kind)
			{
				case relational_expression.production_kind.g_relational_expression_1:
					// traverse syntax tree node associated with production
					// relational-expression: shift-expression

					if (Raise_relational_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_relational_expression))
						Traverse (p_relational_expression.m_shift_expression);
					p_relational_expression.turn_inc ();
					Raise_relational_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_relational_expression);
				break;
				case relational_expression.production_kind.g_relational_expression_2:
					// traverse syntax tree node associated with production
					// relational-expression: relational-expression '<' shift-expression Left

					if (Raise_relational_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_relational_expression))
						Traverse (p_relational_expression.m_relational_expression);
					p_relational_expression.turn_inc ();
					if (Raise_relational_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_relational_expression))
						Traverse (p_relational_expression.m_shift_expression);
					p_relational_expression.turn_inc ();
					Raise_relational_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_relational_expression);
				break;
				case relational_expression.production_kind.g_relational_expression_3:
					// traverse syntax tree node associated with production
					// relational-expression: relational-expression '>' shift-expression Left

					if (Raise_relational_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_relational_expression))
						Traverse (p_relational_expression.m_relational_expression);
					p_relational_expression.turn_inc ();
					if (Raise_relational_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_relational_expression))
						Traverse (p_relational_expression.m_shift_expression);
					p_relational_expression.turn_inc ();
					Raise_relational_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_relational_expression);
				break;
				case relational_expression.production_kind.g_relational_expression_4:
					// traverse syntax tree node associated with production
					// relational-expression: relational-expression '<=' shift-expression Left

					if (Raise_relational_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_relational_expression))
						Traverse (p_relational_expression.m_relational_expression);
					p_relational_expression.turn_inc ();
					if (Raise_relational_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_relational_expression))
						Traverse (p_relational_expression.m_shift_expression);
					p_relational_expression.turn_inc ();
					Raise_relational_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_relational_expression);
				break;
				case relational_expression.production_kind.g_relational_expression_5:
					// traverse syntax tree node associated with production
					// relational-expression: relational-expression '>=' shift-expression Left

					if (Raise_relational_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_relational_expression))
						Traverse (p_relational_expression.m_relational_expression);
					p_relational_expression.turn_inc ();
					if (Raise_relational_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_relational_expression))
						Traverse (p_relational_expression.m_shift_expression);
					p_relational_expression.turn_inc ();
					Raise_relational_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_relational_expression);
				break;
				case relational_expression.production_kind.g_relational_expression_6:
					// traverse syntax tree node associated with production
					// relational-expression: relational-expression is type

					if (Raise_relational_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_relational_expression))
						Traverse (p_relational_expression.m_relational_expression);
					p_relational_expression.turn_inc ();
					if (Raise_relational_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_relational_expression))
						Traverse (p_relational_expression.m_type);
					p_relational_expression.turn_inc ();
					Raise_relational_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_relational_expression);
				break;
				case relational_expression.production_kind.g_relational_expression_7:
					// traverse syntax tree node associated with production
					// relational-expression: relational-expression is pattern

					if (Raise_relational_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_relational_expression))
						Traverse (p_relational_expression.m_relational_expression);
					p_relational_expression.turn_inc ();
					if (Raise_relational_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_relational_expression))
						Traverse (p_relational_expression.m_pattern);
					p_relational_expression.turn_inc ();
					Raise_relational_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_relational_expression);
				break;
				case relational_expression.production_kind.g_relational_expression_8:
					// traverse syntax tree node associated with production
					// relational-expression: relational-expression is null-literal

					if (Raise_relational_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_relational_expression))
						Traverse (p_relational_expression.m_relational_expression);
					p_relational_expression.turn_inc ();
					Raise_relational_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_relational_expression);
				break;
				case relational_expression.production_kind.g_relational_expression_9:
					// traverse syntax tree node associated with production
					// relational-expression: relational-expression as type

					if (Raise_relational_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_relational_expression))
						Traverse (p_relational_expression.m_relational_expression);
					p_relational_expression.turn_inc ();
					if (Raise_relational_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_relational_expression))
						Traverse (p_relational_expression.m_type);
					p_relational_expression.turn_inc ();
					Raise_relational_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_relational_expression);
				break;
			}
			Raise_relational_expression_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_relational_expression);
			p_relational_expression.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule relational-expression
		//

		public void TraverseCommon (relational_expression p_relational_expression)
		{
			relational_expression.production_kind kind = (relational_expression.production_kind) p_relational_expression.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_relational_expression))
			switch (kind)
			{
				case relational_expression.production_kind.g_relational_expression_1:
					// traverse syntax tree node associated with production
					// relational-expression: shift-expression

						TraverseCommon (p_relational_expression.m_shift_expression);
				break;
				case relational_expression.production_kind.g_relational_expression_2:
					// traverse syntax tree node associated with production
					// relational-expression: relational-expression '<' shift-expression Left

						TraverseCommon (p_relational_expression.m_relational_expression);
						TraverseCommon (p_relational_expression.m_lt_op);
						TraverseCommon (p_relational_expression.m_shift_expression);
				break;
				case relational_expression.production_kind.g_relational_expression_3:
					// traverse syntax tree node associated with production
					// relational-expression: relational-expression '>' shift-expression Left

						TraverseCommon (p_relational_expression.m_relational_expression);
						TraverseCommon (p_relational_expression.m_gt_op);
						TraverseCommon (p_relational_expression.m_shift_expression);
				break;
				case relational_expression.production_kind.g_relational_expression_4:
					// traverse syntax tree node associated with production
					// relational-expression: relational-expression '<=' shift-expression Left

						TraverseCommon (p_relational_expression.m_relational_expression);
						TraverseCommon (p_relational_expression.m_lteq_op);
						TraverseCommon (p_relational_expression.m_shift_expression);
				break;
				case relational_expression.production_kind.g_relational_expression_5:
					// traverse syntax tree node associated with production
					// relational-expression: relational-expression '>=' shift-expression Left

						TraverseCommon (p_relational_expression.m_relational_expression);
						TraverseCommon (p_relational_expression.m_gteq_op);
						TraverseCommon (p_relational_expression.m_shift_expression);
				break;
				case relational_expression.production_kind.g_relational_expression_6:
					// traverse syntax tree node associated with production
					// relational-expression: relational-expression is type

						TraverseCommon (p_relational_expression.m_relational_expression);
						TraverseCommon (p_relational_expression.m_is);
						TraverseCommon (p_relational_expression.m_type);
				break;
				case relational_expression.production_kind.g_relational_expression_7:
					// traverse syntax tree node associated with production
					// relational-expression: relational-expression is pattern

						TraverseCommon (p_relational_expression.m_relational_expression);
						TraverseCommon (p_relational_expression.m_is);
						TraverseCommon (p_relational_expression.m_pattern);
				break;
				case relational_expression.production_kind.g_relational_expression_8:
					// traverse syntax tree node associated with production
					// relational-expression: relational-expression is null-literal

						TraverseCommon (p_relational_expression.m_relational_expression);
						TraverseCommon (p_relational_expression.m_is);
						TraverseCommon (p_relational_expression.m_null_literal);
				break;
				case relational_expression.production_kind.g_relational_expression_9:
					// traverse syntax tree node associated with production
					// relational-expression: relational-expression as type

						TraverseCommon (p_relational_expression.m_relational_expression);
						TraverseCommon (p_relational_expression.m_as);
						TraverseCommon (p_relational_expression.m_type);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_relational_expression);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule relational-expression

		//
		// create syntax tree node associated with production
		// relational-expression: shift-expression

		//

		public relational_expression relational_expression_1 (shift_expression p_shift_expression)
		{
			relational_expression p_relational_expression_ref = new relational_expression(p_shift_expression);
			p_shift_expression.parent = p_relational_expression_ref;
			Raise_relational_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, relational_expression.production_kind.g_relational_expression_1, p_relational_expression_ref);
			return p_relational_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// relational-expression: relational-expression '<' shift-expression Left

		//

		public relational_expression relational_expression_2 (relational_expression p_relational_expression, SyntaxTreeToken p_token, shift_expression p_shift_expression)
		{
			relational_expression p_relational_expression_ref = new relational_expression(p_relational_expression, p_token, p_shift_expression, 2);
			p_relational_expression.parent = p_relational_expression_ref;
			p_token.parent = p_relational_expression_ref;
			p_shift_expression.parent = p_relational_expression_ref;
			Raise_relational_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, relational_expression.production_kind.g_relational_expression_2, p_relational_expression_ref);
			return p_relational_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// relational-expression: relational-expression '>' shift-expression Left

		//

		public relational_expression relational_expression_3 (relational_expression p_relational_expression, SyntaxTreeToken p_token, shift_expression p_shift_expression)
		{
			relational_expression p_relational_expression_ref = new relational_expression(p_relational_expression, p_token, p_shift_expression, 3);
			p_relational_expression.parent = p_relational_expression_ref;
			p_token.parent = p_relational_expression_ref;
			p_shift_expression.parent = p_relational_expression_ref;
			Raise_relational_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, relational_expression.production_kind.g_relational_expression_3, p_relational_expression_ref);
			return p_relational_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// relational-expression: relational-expression '<=' shift-expression Left

		//

		public relational_expression relational_expression_4 (relational_expression p_relational_expression, SyntaxTreeToken p_token, shift_expression p_shift_expression)
		{
			relational_expression p_relational_expression_ref = new relational_expression(p_relational_expression, p_token, p_shift_expression, 4);
			p_relational_expression.parent = p_relational_expression_ref;
			p_token.parent = p_relational_expression_ref;
			p_shift_expression.parent = p_relational_expression_ref;
			Raise_relational_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, relational_expression.production_kind.g_relational_expression_4, p_relational_expression_ref);
			return p_relational_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// relational-expression: relational-expression '>=' shift-expression Left

		//

		public relational_expression relational_expression_5 (relational_expression p_relational_expression, SyntaxTreeToken p_token, shift_expression p_shift_expression)
		{
			relational_expression p_relational_expression_ref = new relational_expression(p_relational_expression, p_token, p_shift_expression, 5);
			p_relational_expression.parent = p_relational_expression_ref;
			p_token.parent = p_relational_expression_ref;
			p_shift_expression.parent = p_relational_expression_ref;
			Raise_relational_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, relational_expression.production_kind.g_relational_expression_5, p_relational_expression_ref);
			return p_relational_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// relational-expression: relational-expression is type

		//

		public relational_expression relational_expression_6 (relational_expression p_relational_expression, SyntaxTreeToken p_token, type p_type)
		{
			relational_expression p_relational_expression_ref = new relational_expression(p_relational_expression, p_token, p_type, 6);
			p_relational_expression.parent = p_relational_expression_ref;
			p_token.parent = p_relational_expression_ref;
			p_type.parent = p_relational_expression_ref;
			Raise_relational_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, relational_expression.production_kind.g_relational_expression_6, p_relational_expression_ref);
			return p_relational_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// relational-expression: relational-expression is pattern

		//

		public relational_expression relational_expression_7 (relational_expression p_relational_expression, SyntaxTreeToken p_token, pattern p_pattern)
		{
			relational_expression p_relational_expression_ref = new relational_expression(p_relational_expression, p_token, p_pattern);
			p_relational_expression.parent = p_relational_expression_ref;
			p_token.parent = p_relational_expression_ref;
			p_pattern.parent = p_relational_expression_ref;
			Raise_relational_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, relational_expression.production_kind.g_relational_expression_7, p_relational_expression_ref);
			return p_relational_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// relational-expression: relational-expression is null-literal

		//

		public relational_expression relational_expression_8 (relational_expression p_relational_expression, SyntaxTreeToken p_token, SyntaxTreeToken p_token_1)
		{
			relational_expression p_relational_expression_ref = new relational_expression(p_relational_expression, p_token, p_token_1);
			p_relational_expression.parent = p_relational_expression_ref;
			p_token.parent = p_relational_expression_ref;
			p_token_1.parent = p_relational_expression_ref;
			Raise_relational_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, relational_expression.production_kind.g_relational_expression_8, p_relational_expression_ref);
			return p_relational_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// relational-expression: relational-expression as type

		//

		public relational_expression relational_expression_9 (relational_expression p_relational_expression, SyntaxTreeToken p_token, type p_type)
		{
			relational_expression p_relational_expression_ref = new relational_expression(p_relational_expression, p_token, p_type, 9);
			p_relational_expression.parent = p_relational_expression_ref;
			p_token.parent = p_relational_expression_ref;
			p_type.parent = p_relational_expression_ref;
			Raise_relational_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, relational_expression.production_kind.g_relational_expression_9, p_relational_expression_ref);
			return p_relational_expression_ref;
		}
		#endregion
	};
}
