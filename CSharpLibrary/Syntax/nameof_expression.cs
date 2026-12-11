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
	// class associated with syntax rule nameof-expression
	//

	[DataContract]
	public class	nameof_expression : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule nameof-expression
		public enum production_kind : ushort	// enumerated production(s) of syntax rule nameof-expression
		{
			g_nameof_expression_1 = 1,	// nameof '(' named-entity ')'

		};
		#endregion
		#region production markers associated with the syntax rule nameof-expression

		// markers associated with production: nameof-expression -> nameof '(' named-entity ')'

		public enum production_marker_1 : ushort
		{
			m_named_entity,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule nameof-expression

		// Constructor declaration(s) associated with production(s) of syntax rule nameof-expression

		//
		// Constructor associated with the following production(s)
		// nameof-expression -> nameof '(' named-entity ')'

		//

		public nameof_expression (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, named_entity p_named_entity, SyntaxTreeToken p_token_2) : base ((uint) ProductionID._nameof_expression_ID, (uint) production_kind.g_nameof_expression_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_nameof = p_token;
			children[1] = m_lrb = p_token_1;
			children[2] = m_named_entity = p_named_entity;
			children[3] = m_rrb = p_token_2;
		}

		public nameof_expression () { }

		// Copy constructor

		public nameof_expression (nameof_expression p_nameof_expression) : base (p_nameof_expression.id, p_nameof_expression.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_nameof_expression.appInfo;
			switch ((production_kind) p_nameof_expression.kind)
			{
				case production_kind.g_nameof_expression_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_nameof = (p_nameof_expression.m_nameof != null) ? new SyntaxTreeToken (p_nameof_expression.m_nameof) : null) != null) m_nameof.parent = this;
					if ((children [1] = m_lrb = (p_nameof_expression.m_lrb != null) ? new SyntaxTreeToken (p_nameof_expression.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [2] = m_named_entity = (p_nameof_expression.m_named_entity != null) ? new named_entity (p_nameof_expression.m_named_entity) : null) != null) m_named_entity.parent = this;
					if ((children [3] = m_rrb = (p_nameof_expression.m_rrb != null) ? new SyntaxTreeToken (p_nameof_expression.m_rrb) : null) != null) m_rrb.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "nameof_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new nameof_expression (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_nameof?.Dispose ();
			m_lrb?.Dispose ();
			m_named_entity?.Dispose ();
			m_rrb?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule nameof-expression

		// Content changing function(s) associated with production(s) of syntax rule nameof-expression

		//
		// Content changing function associated with following production(s)
		// nameof-expression -> nameof '(' named-entity ')'

		//

		public void change(SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, named_entity p_named_entity, SyntaxTreeToken p_token_2)
		{
			_init ();
			this.kind = (uint) production_kind.g_nameof_expression_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_nameof = p_token;
			children [1] = m_lrb = p_token_1;
			children [2] = m_named_entity = p_named_entity;
			children [3] = m_rrb = p_token_2;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule nameof-expression
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_nameof != null) && m_nameof.checkInclusion (element) ||
				(m_lrb != null) && m_lrb.checkInclusion (element) ||
				(m_named_entity != null) && m_named_entity.checkInclusion (element) ||
				(m_rrb != null) && m_rrb.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule nameof-expression

		//
		// emit production tree node associated with any production of syntax rule nameof-expression
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_nameof_expression_1:
					// emit syntax tree node associated with production
					// nameof-expression: nameof '(' named-entity ')'

					s += m_nameof.Emit (depth - 1);
					s += " ";
					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_named_entity.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule nameof-expression
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "nameof_expression (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_nameof_expression_1:
					// emit syntax tree node associated with production
					// nameof-expression: nameof '(' named-entity ')'

					s += "nameof";
					s += ' ';
					s += "lrb";
					s += ' ';
					s += m_named_entity.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rrb";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule nameof-expression

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule nameof-expression with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			nameof_expression.production_kind kind = (nameof_expression.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case nameof_expression.production_kind.g_nameof_expression_1:
					// traverse syntax tree node associated with production
					// nameof-expression: nameof '(' named-entity ')'

						m_nameof.Visit (visitor, appData);
						m_lrb.Visit (visitor, appData);
						m_named_entity.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_nameof?.reparent (this);
			m_lrb?.reparent (this);
			m_named_entity?.reparent (this);
			m_rrb?.reparent (this);
		}

		//
		// initialize object associated with syntax rule nameof-expression
		//

		public void _init ()
		{
			m_nameof = null;
			m_lrb = null;
			m_named_entity = null;
			m_rrb = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule nameof-expression

		// counter of all nodes associated with syntax rule nameof-expression
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule nameof-expression
		[DataMember (Name = "m_nameof")] public SyntaxTreeToken m_nameof { get; private set; }
		[DataMember (Name = "m_lrb")] public SyntaxTreeToken m_lrb { get; private set; }
		[DataMember (Name = "m_named_entity")] public named_entity m_named_entity { get; private set; }
		[DataMember (Name = "m_rrb")] public SyntaxTreeToken m_rrb { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule nameof-expression

		// delegate function (callback) prototype associated with syntax rule nameof-expression
		public delegate bool nameof_expression_Callback (SyntaxTreeCallbackReason reason, nameof_expression.production_kind kind, nameof_expression p_nameof_expression);

		// event associated with syntax rule nameof-expression
		public event nameof_expression_Callback nameof_expression_Event;

		// event trigger associated with syntax rule nameof-expression
		public bool Raise_nameof_expression_Event (SyntaxTreeCallbackReason reason, nameof_expression.production_kind kind, nameof_expression p_nameof_expression)
		{
			bool? status = nameof_expression_Event?.Invoke (reason, kind, p_nameof_expression);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule nameof-expression
		//
		// traverse syntax tree node associated with any production of syntax rule nameof-expression
		//

		public void Traverse (nameof_expression p_nameof_expression)
		{
			if (p_nameof_expression.isLocked())
				return;
			p_nameof_expression.dolock();
			nameof_expression.production_kind kind = (nameof_expression.production_kind) p_nameof_expression.kind;
			p_nameof_expression.turn_reset ();
			if (Raise_nameof_expression_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_nameof_expression))
			switch (kind)
			{
				case nameof_expression.production_kind.g_nameof_expression_1:
					// traverse syntax tree node associated with production
					// nameof-expression: nameof '(' named-entity ')'

					if (Raise_nameof_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_nameof_expression))
						Traverse (p_nameof_expression.m_named_entity);
					p_nameof_expression.turn_inc ();
					Raise_nameof_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_nameof_expression);
				break;
			}
			Raise_nameof_expression_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_nameof_expression);
			p_nameof_expression.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule nameof-expression
		//

		public void TraverseCommon (nameof_expression p_nameof_expression)
		{
			nameof_expression.production_kind kind = (nameof_expression.production_kind) p_nameof_expression.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_nameof_expression))
			switch (kind)
			{
				case nameof_expression.production_kind.g_nameof_expression_1:
					// traverse syntax tree node associated with production
					// nameof-expression: nameof '(' named-entity ')'

						TraverseCommon (p_nameof_expression.m_nameof);
						TraverseCommon (p_nameof_expression.m_lrb);
						TraverseCommon (p_nameof_expression.m_named_entity);
						TraverseCommon (p_nameof_expression.m_rrb);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_nameof_expression);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule nameof-expression

		//
		// create syntax tree node associated with production
		// nameof-expression: nameof '(' named-entity ')'

		//

		public nameof_expression nameof_expression_1 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, named_entity p_named_entity, SyntaxTreeToken p_token_2)
		{
			nameof_expression p_nameof_expression_ref = new nameof_expression(p_token, p_token_1, p_named_entity, p_token_2);
			p_token.parent = p_nameof_expression_ref;
			p_token_1.parent = p_nameof_expression_ref;
			p_named_entity.parent = p_nameof_expression_ref;
			p_token_2.parent = p_nameof_expression_ref;
			Raise_nameof_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, nameof_expression.production_kind.g_nameof_expression_1, p_nameof_expression_ref);
			return p_nameof_expression_ref;
		}
		#endregion
	};
}
