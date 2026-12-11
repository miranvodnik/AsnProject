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
	// class associated with syntax rule cast-expression
	//

	[DataContract]
	public class	cast_expression : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule cast-expression
		public enum production_kind : ushort	// enumerated production(s) of syntax rule cast-expression
		{
			g_cast_expression_1 = 1,	// '(' type ')' unary-expression

		};
		#endregion
		#region production markers associated with the syntax rule cast-expression

		// markers associated with production: cast-expression -> '(' type ')' unary-expression

		public enum production_marker_1 : ushort
		{
			m_type,
			m_unary_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule cast-expression

		// Constructor declaration(s) associated with production(s) of syntax rule cast-expression

		//
		// Constructor associated with the following production(s)
		// cast-expression -> '(' type ')' unary-expression

		//

		public cast_expression (SyntaxTreeToken p_token, type p_type, SyntaxTreeToken p_token_1, unary_expression p_unary_expression) : base ((uint) ProductionID._cast_expression_ID, (uint) production_kind.g_cast_expression_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_lrb = p_token;
			children[1] = m_type = p_type;
			children[2] = m_rrb = p_token_1;
			children[3] = m_unary_expression = p_unary_expression;
		}

		public cast_expression () { }

		// Copy constructor

		public cast_expression (cast_expression p_cast_expression) : base (p_cast_expression.id, p_cast_expression.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_cast_expression.appInfo;
			switch ((production_kind) p_cast_expression.kind)
			{
				case production_kind.g_cast_expression_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_lrb = (p_cast_expression.m_lrb != null) ? new SyntaxTreeToken (p_cast_expression.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [1] = m_type = (p_cast_expression.m_type != null) ? new type (p_cast_expression.m_type) : null) != null) m_type.parent = this;
					if ((children [2] = m_rrb = (p_cast_expression.m_rrb != null) ? new SyntaxTreeToken (p_cast_expression.m_rrb) : null) != null) m_rrb.parent = this;
					if ((children [3] = m_unary_expression = (p_cast_expression.m_unary_expression != null) ? new unary_expression (p_cast_expression.m_unary_expression) : null) != null) m_unary_expression.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "cast_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new cast_expression (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_lrb?.Dispose ();
			m_type?.Dispose ();
			m_rrb?.Dispose ();
			m_unary_expression?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule cast-expression

		// Content changing function(s) associated with production(s) of syntax rule cast-expression

		//
		// Content changing function associated with following production(s)
		// cast-expression -> '(' type ')' unary-expression

		//

		public void change(SyntaxTreeToken p_token, type p_type, SyntaxTreeToken p_token_1, unary_expression p_unary_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_cast_expression_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_lrb = p_token;
			children [1] = m_type = p_type;
			children [2] = m_rrb = p_token_1;
			children [3] = m_unary_expression = p_unary_expression;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule cast-expression
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_lrb != null) && m_lrb.checkInclusion (element) ||
				(m_type != null) && m_type.checkInclusion (element) ||
				(m_rrb != null) && m_rrb.checkInclusion (element) ||
				(m_unary_expression != null) && m_unary_expression.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule cast-expression

		//
		// emit production tree node associated with any production of syntax rule cast-expression
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_cast_expression_1:
					// emit syntax tree node associated with production
					// cast-expression: '(' type ')' unary-expression

					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_type.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
					s += " ";
					s += m_unary_expression.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule cast-expression
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "cast_expression (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_cast_expression_1:
					// emit syntax tree node associated with production
					// cast-expression: '(' type ')' unary-expression

					s += "lrb";
					s += ' ';
					s += m_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rrb";
					s += ' ';
					s += m_unary_expression.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule cast-expression

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule cast-expression with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			cast_expression.production_kind kind = (cast_expression.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case cast_expression.production_kind.g_cast_expression_1:
					// traverse syntax tree node associated with production
					// cast-expression: '(' type ')' unary-expression

						m_lrb.Visit (visitor, appData);
						m_type.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
						m_unary_expression.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_lrb?.reparent (this);
			m_type?.reparent (this);
			m_rrb?.reparent (this);
			m_unary_expression?.reparent (this);
		}

		//
		// initialize object associated with syntax rule cast-expression
		//

		public void _init ()
		{
			m_lrb = null;
			m_type = null;
			m_rrb = null;
			m_unary_expression = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule cast-expression

		// counter of all nodes associated with syntax rule cast-expression
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule cast-expression
		[DataMember (Name = "m_lrb")] public SyntaxTreeToken m_lrb { get; private set; }
		[DataMember (Name = "m_type")] public type m_type { get; private set; }
		[DataMember (Name = "m_rrb")] public SyntaxTreeToken m_rrb { get; private set; }
		[DataMember (Name = "m_unary_expression")] public unary_expression m_unary_expression { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule cast-expression

		// delegate function (callback) prototype associated with syntax rule cast-expression
		public delegate bool cast_expression_Callback (SyntaxTreeCallbackReason reason, cast_expression.production_kind kind, cast_expression p_cast_expression);

		// event associated with syntax rule cast-expression
		public event cast_expression_Callback cast_expression_Event;

		// event trigger associated with syntax rule cast-expression
		public bool Raise_cast_expression_Event (SyntaxTreeCallbackReason reason, cast_expression.production_kind kind, cast_expression p_cast_expression)
		{
			bool? status = cast_expression_Event?.Invoke (reason, kind, p_cast_expression);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule cast-expression
		//
		// traverse syntax tree node associated with any production of syntax rule cast-expression
		//

		public void Traverse (cast_expression p_cast_expression)
		{
			if (p_cast_expression.isLocked())
				return;
			p_cast_expression.dolock();
			cast_expression.production_kind kind = (cast_expression.production_kind) p_cast_expression.kind;
			p_cast_expression.turn_reset ();
			if (Raise_cast_expression_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_cast_expression))
			switch (kind)
			{
				case cast_expression.production_kind.g_cast_expression_1:
					// traverse syntax tree node associated with production
					// cast-expression: '(' type ')' unary-expression

					if (Raise_cast_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_cast_expression))
						Traverse (p_cast_expression.m_type);
					p_cast_expression.turn_inc ();
					if (Raise_cast_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_cast_expression))
						Traverse (p_cast_expression.m_unary_expression);
					p_cast_expression.turn_inc ();
					Raise_cast_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_cast_expression);
				break;
			}
			Raise_cast_expression_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_cast_expression);
			p_cast_expression.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule cast-expression
		//

		public void TraverseCommon (cast_expression p_cast_expression)
		{
			cast_expression.production_kind kind = (cast_expression.production_kind) p_cast_expression.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_cast_expression))
			switch (kind)
			{
				case cast_expression.production_kind.g_cast_expression_1:
					// traverse syntax tree node associated with production
					// cast-expression: '(' type ')' unary-expression

						TraverseCommon (p_cast_expression.m_lrb);
						TraverseCommon (p_cast_expression.m_type);
						TraverseCommon (p_cast_expression.m_rrb);
						TraverseCommon (p_cast_expression.m_unary_expression);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_cast_expression);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule cast-expression

		//
		// create syntax tree node associated with production
		// cast-expression: '(' type ')' unary-expression

		//

		public cast_expression cast_expression_1 (SyntaxTreeToken p_token, type p_type, SyntaxTreeToken p_token_1, unary_expression p_unary_expression)
		{
			cast_expression p_cast_expression_ref = new cast_expression(p_token, p_type, p_token_1, p_unary_expression);
			p_token.parent = p_cast_expression_ref;
			p_type.parent = p_cast_expression_ref;
			p_token_1.parent = p_cast_expression_ref;
			p_unary_expression.parent = p_cast_expression_ref;
			Raise_cast_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, cast_expression.production_kind.g_cast_expression_1, p_cast_expression_ref);
			return p_cast_expression_ref;
		}
		#endregion
	};
}
