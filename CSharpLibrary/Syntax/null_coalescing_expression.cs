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
	// class associated with syntax rule null-coalescing-expression
	//

	[DataContract]
	public class	null_coalescing_expression : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule null-coalescing-expression
		public enum production_kind : ushort	// enumerated production(s) of syntax rule null-coalescing-expression
		{
			g_null_coalescing_expression_1 = 1,	// conditional-or-expression

			g_null_coalescing_expression_2 = 2,	// conditional-or-expression '??' null-coalescing-expression

			g_null_coalescing_expression_3 = 3,	// throw-expression

		};
		#endregion
		#region production markers associated with the syntax rule null-coalescing-expression

		// markers associated with production: null-coalescing-expression -> conditional-or-expression

		public enum production_marker_1 : ushort
		{
			m_conditional_or_expression,
			final
		};

		// markers associated with production: null-coalescing-expression -> conditional-or-expression '??' null-coalescing-expression

		public enum production_marker_2 : ushort
		{
			m_conditional_or_expression,
			m_null_coalescing_expression,
			final
		};

		// markers associated with production: null-coalescing-expression -> throw-expression

		public enum production_marker_3 : ushort
		{
			m_throw_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule null-coalescing-expression

		// Constructor declaration(s) associated with production(s) of syntax rule null-coalescing-expression

		//
		// Constructor associated with the following production(s)
		// null-coalescing-expression -> conditional-or-expression

		//

		public null_coalescing_expression (conditional_or_expression p_conditional_or_expression) : base ((uint) ProductionID._null_coalescing_expression_ID, (uint) production_kind.g_null_coalescing_expression_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_conditional_or_expression = p_conditional_or_expression;
		}

		//
		// Constructor associated with the following production(s)
		// null-coalescing-expression -> conditional-or-expression '??' null-coalescing-expression

		//

		public null_coalescing_expression (conditional_or_expression p_conditional_or_expression, SyntaxTreeToken p_token, null_coalescing_expression p_null_coalescing_expression) : base ((uint) ProductionID._null_coalescing_expression_ID, (uint) production_kind.g_null_coalescing_expression_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_conditional_or_expression = p_conditional_or_expression;
			children[1] = m_nullc_op = p_token;
			children[2] = m_null_coalescing_expression = p_null_coalescing_expression;
		}

		//
		// Constructor associated with the following production(s)
		// null-coalescing-expression -> throw-expression

		//

		public null_coalescing_expression (throw_expression p_throw_expression) : base ((uint) ProductionID._null_coalescing_expression_ID, (uint) production_kind.g_null_coalescing_expression_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_throw_expression = p_throw_expression;
		}

		public null_coalescing_expression () { }

		// Copy constructor

		public null_coalescing_expression (null_coalescing_expression p_null_coalescing_expression) : base (p_null_coalescing_expression.id, p_null_coalescing_expression.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_null_coalescing_expression.appInfo;
			switch ((production_kind) p_null_coalescing_expression.kind)
			{
				case production_kind.g_null_coalescing_expression_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_conditional_or_expression = (p_null_coalescing_expression.m_conditional_or_expression != null) ? new conditional_or_expression (p_null_coalescing_expression.m_conditional_or_expression) : null) != null) m_conditional_or_expression.parent = this;
					break;
				case production_kind.g_null_coalescing_expression_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_conditional_or_expression = (p_null_coalescing_expression.m_conditional_or_expression != null) ? new conditional_or_expression (p_null_coalescing_expression.m_conditional_or_expression) : null) != null) m_conditional_or_expression.parent = this;
					if ((children [1] = m_nullc_op = (p_null_coalescing_expression.m_nullc_op != null) ? new SyntaxTreeToken (p_null_coalescing_expression.m_nullc_op) : null) != null) m_nullc_op.parent = this;
					if ((children [2] = m_null_coalescing_expression = (p_null_coalescing_expression.m_null_coalescing_expression != null) ? new null_coalescing_expression (p_null_coalescing_expression.m_null_coalescing_expression) : null) != null) m_null_coalescing_expression.parent = this;
					break;
				case production_kind.g_null_coalescing_expression_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_throw_expression = (p_null_coalescing_expression.m_throw_expression != null) ? new throw_expression (p_null_coalescing_expression.m_throw_expression) : null) != null) m_throw_expression.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "null_coalescing_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new null_coalescing_expression (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_conditional_or_expression?.Dispose ();
			m_nullc_op?.Dispose ();
			m_null_coalescing_expression?.Dispose ();
			m_throw_expression?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule null-coalescing-expression

		// Content changing function(s) associated with production(s) of syntax rule null-coalescing-expression

		//
		// Content changing function associated with following production(s)
		// null-coalescing-expression -> conditional-or-expression

		//

		public void change(conditional_or_expression p_conditional_or_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_null_coalescing_expression_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_conditional_or_expression = p_conditional_or_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// null-coalescing-expression -> conditional-or-expression '??' null-coalescing-expression

		//

		public void change(conditional_or_expression p_conditional_or_expression, SyntaxTreeToken p_token, null_coalescing_expression p_null_coalescing_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_null_coalescing_expression_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_conditional_or_expression = p_conditional_or_expression;
			children [1] = m_nullc_op = p_token;
			children [2] = m_null_coalescing_expression = p_null_coalescing_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// null-coalescing-expression -> throw-expression

		//

		public void change(throw_expression p_throw_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_null_coalescing_expression_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_throw_expression = p_throw_expression;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule null-coalescing-expression
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_conditional_or_expression != null) && m_conditional_or_expression.checkInclusion (element) ||
				(m_nullc_op != null) && m_nullc_op.checkInclusion (element) ||
				(m_null_coalescing_expression != null) && m_null_coalescing_expression.checkInclusion (element) ||
				(m_throw_expression != null) && m_throw_expression.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule null-coalescing-expression

		//
		// emit production tree node associated with any production of syntax rule null-coalescing-expression
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_null_coalescing_expression_1:
					// emit syntax tree node associated with production
					// null-coalescing-expression: conditional-or-expression

					s += m_conditional_or_expression.Emit (depth - 1);
				break;
				case production_kind.g_null_coalescing_expression_2:
					// emit syntax tree node associated with production
					// null-coalescing-expression: conditional-or-expression '??' null-coalescing-expression

					s += m_conditional_or_expression.Emit (depth - 1);
					s += " ";
					s += m_nullc_op.Emit (depth - 1);
					s += " ";
					s += m_null_coalescing_expression.Emit (depth - 1);
				break;
				case production_kind.g_null_coalescing_expression_3:
					// emit syntax tree node associated with production
					// null-coalescing-expression: throw-expression

					s += m_throw_expression.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule null-coalescing-expression
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "null_coalescing_expression (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_null_coalescing_expression_1:
					// emit syntax tree node associated with production
					// null-coalescing-expression: conditional-or-expression

					s += m_conditional_or_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_null_coalescing_expression_2:
					// emit syntax tree node associated with production
					// null-coalescing-expression: conditional-or-expression '??' null-coalescing-expression

					s += m_conditional_or_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "nullc_op";
					s += ' ';
					s += m_null_coalescing_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_null_coalescing_expression_3:
					// emit syntax tree node associated with production
					// null-coalescing-expression: throw-expression

					s += m_throw_expression.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule null-coalescing-expression

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule null-coalescing-expression with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			null_coalescing_expression.production_kind kind = (null_coalescing_expression.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case null_coalescing_expression.production_kind.g_null_coalescing_expression_1:
					// traverse syntax tree node associated with production
					// null-coalescing-expression: conditional-or-expression

						m_conditional_or_expression.Visit (visitor, appData);
				break;
				case null_coalescing_expression.production_kind.g_null_coalescing_expression_2:
					// traverse syntax tree node associated with production
					// null-coalescing-expression: conditional-or-expression '??' null-coalescing-expression

						m_conditional_or_expression.Visit (visitor, appData);
						m_nullc_op.Visit (visitor, appData);
						m_null_coalescing_expression.Visit (visitor, appData);
				break;
				case null_coalescing_expression.production_kind.g_null_coalescing_expression_3:
					// traverse syntax tree node associated with production
					// null-coalescing-expression: throw-expression

						m_throw_expression.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_conditional_or_expression?.reparent (this);
			m_nullc_op?.reparent (this);
			m_null_coalescing_expression?.reparent (this);
			m_throw_expression?.reparent (this);
		}

		//
		// initialize object associated with syntax rule null-coalescing-expression
		//

		public void _init ()
		{
			m_conditional_or_expression = null;
			m_nullc_op = null;
			m_null_coalescing_expression = null;
			m_throw_expression = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule null-coalescing-expression

		// counter of all nodes associated with syntax rule null-coalescing-expression
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule null-coalescing-expression
		[DataMember (Name = "m_conditional_or_expression")] public conditional_or_expression m_conditional_or_expression { get; private set; }
		[DataMember (Name = "m_nullc_op")] public SyntaxTreeToken m_nullc_op { get; private set; }
		[DataMember (Name = "m_null_coalescing_expression")] public null_coalescing_expression m_null_coalescing_expression { get; private set; }
		[DataMember (Name = "m_throw_expression")] public throw_expression m_throw_expression { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule null-coalescing-expression

		// delegate function (callback) prototype associated with syntax rule null-coalescing-expression
		public delegate bool null_coalescing_expression_Callback (SyntaxTreeCallbackReason reason, null_coalescing_expression.production_kind kind, null_coalescing_expression p_null_coalescing_expression);

		// event associated with syntax rule null-coalescing-expression
		public event null_coalescing_expression_Callback null_coalescing_expression_Event;

		// event trigger associated with syntax rule null-coalescing-expression
		public bool Raise_null_coalescing_expression_Event (SyntaxTreeCallbackReason reason, null_coalescing_expression.production_kind kind, null_coalescing_expression p_null_coalescing_expression)
		{
			bool? status = null_coalescing_expression_Event?.Invoke (reason, kind, p_null_coalescing_expression);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule null-coalescing-expression
		//
		// traverse syntax tree node associated with any production of syntax rule null-coalescing-expression
		//

		public void Traverse (null_coalescing_expression p_null_coalescing_expression)
		{
			if (p_null_coalescing_expression.isLocked())
				return;
			p_null_coalescing_expression.dolock();
			null_coalescing_expression.production_kind kind = (null_coalescing_expression.production_kind) p_null_coalescing_expression.kind;
			p_null_coalescing_expression.turn_reset ();
			if (Raise_null_coalescing_expression_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_null_coalescing_expression))
			switch (kind)
			{
				case null_coalescing_expression.production_kind.g_null_coalescing_expression_1:
					// traverse syntax tree node associated with production
					// null-coalescing-expression: conditional-or-expression

					if (Raise_null_coalescing_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_null_coalescing_expression))
						Traverse (p_null_coalescing_expression.m_conditional_or_expression);
					p_null_coalescing_expression.turn_inc ();
					Raise_null_coalescing_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_null_coalescing_expression);
				break;
				case null_coalescing_expression.production_kind.g_null_coalescing_expression_2:
					// traverse syntax tree node associated with production
					// null-coalescing-expression: conditional-or-expression '??' null-coalescing-expression

					if (Raise_null_coalescing_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_null_coalescing_expression))
						Traverse (p_null_coalescing_expression.m_conditional_or_expression);
					p_null_coalescing_expression.turn_inc ();
					if (Raise_null_coalescing_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_null_coalescing_expression))
						Traverse (p_null_coalescing_expression.m_null_coalescing_expression);
					p_null_coalescing_expression.turn_inc ();
					Raise_null_coalescing_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_null_coalescing_expression);
				break;
				case null_coalescing_expression.production_kind.g_null_coalescing_expression_3:
					// traverse syntax tree node associated with production
					// null-coalescing-expression: throw-expression

					if (Raise_null_coalescing_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_null_coalescing_expression))
						Traverse (p_null_coalescing_expression.m_throw_expression);
					p_null_coalescing_expression.turn_inc ();
					Raise_null_coalescing_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_null_coalescing_expression);
				break;
			}
			Raise_null_coalescing_expression_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_null_coalescing_expression);
			p_null_coalescing_expression.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule null-coalescing-expression
		//

		public void TraverseCommon (null_coalescing_expression p_null_coalescing_expression)
		{
			null_coalescing_expression.production_kind kind = (null_coalescing_expression.production_kind) p_null_coalescing_expression.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_null_coalescing_expression))
			switch (kind)
			{
				case null_coalescing_expression.production_kind.g_null_coalescing_expression_1:
					// traverse syntax tree node associated with production
					// null-coalescing-expression: conditional-or-expression

						TraverseCommon (p_null_coalescing_expression.m_conditional_or_expression);
				break;
				case null_coalescing_expression.production_kind.g_null_coalescing_expression_2:
					// traverse syntax tree node associated with production
					// null-coalescing-expression: conditional-or-expression '??' null-coalescing-expression

						TraverseCommon (p_null_coalescing_expression.m_conditional_or_expression);
						TraverseCommon (p_null_coalescing_expression.m_nullc_op);
						TraverseCommon (p_null_coalescing_expression.m_null_coalescing_expression);
				break;
				case null_coalescing_expression.production_kind.g_null_coalescing_expression_3:
					// traverse syntax tree node associated with production
					// null-coalescing-expression: throw-expression

						TraverseCommon (p_null_coalescing_expression.m_throw_expression);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_null_coalescing_expression);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule null-coalescing-expression

		//
		// create syntax tree node associated with production
		// null-coalescing-expression: conditional-or-expression

		//

		public null_coalescing_expression null_coalescing_expression_1 (conditional_or_expression p_conditional_or_expression)
		{
			null_coalescing_expression p_null_coalescing_expression_ref = new null_coalescing_expression(p_conditional_or_expression);
			p_conditional_or_expression.parent = p_null_coalescing_expression_ref;
			Raise_null_coalescing_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, null_coalescing_expression.production_kind.g_null_coalescing_expression_1, p_null_coalescing_expression_ref);
			return p_null_coalescing_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// null-coalescing-expression: conditional-or-expression '??' null-coalescing-expression

		//

		public null_coalescing_expression null_coalescing_expression_2 (conditional_or_expression p_conditional_or_expression, SyntaxTreeToken p_token, null_coalescing_expression p_null_coalescing_expression)
		{
			null_coalescing_expression p_null_coalescing_expression_ref = new null_coalescing_expression(p_conditional_or_expression, p_token, p_null_coalescing_expression);
			p_conditional_or_expression.parent = p_null_coalescing_expression_ref;
			p_token.parent = p_null_coalescing_expression_ref;
			p_null_coalescing_expression.parent = p_null_coalescing_expression_ref;
			Raise_null_coalescing_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, null_coalescing_expression.production_kind.g_null_coalescing_expression_2, p_null_coalescing_expression_ref);
			return p_null_coalescing_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// null-coalescing-expression: throw-expression

		//

		public null_coalescing_expression null_coalescing_expression_3 (throw_expression p_throw_expression)
		{
			null_coalescing_expression p_null_coalescing_expression_ref = new null_coalescing_expression(p_throw_expression);
			p_throw_expression.parent = p_null_coalescing_expression_ref;
			Raise_null_coalescing_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, null_coalescing_expression.production_kind.g_null_coalescing_expression_3, p_null_coalescing_expression_ref);
			return p_null_coalescing_expression_ref;
		}
		#endregion
	};
}
