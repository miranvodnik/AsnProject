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
	// class associated with syntax rule addressof-expression
	//

	[DataContract]
	public class	addressof_expression : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule addressof-expression
		public enum production_kind : ushort	// enumerated production(s) of syntax rule addressof-expression
		{
			g_addressof_expression_1 = 1,	// '&' unary-expression

		};
		#endregion
		#region production markers associated with the syntax rule addressof-expression

		// markers associated with production: addressof-expression -> '&' unary-expression

		public enum production_marker_1 : ushort
		{
			m_unary_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule addressof-expression

		// Constructor declaration(s) associated with production(s) of syntax rule addressof-expression

		//
		// Constructor associated with the following production(s)
		// addressof-expression -> '&' unary-expression

		//

		public addressof_expression (SyntaxTreeToken p_token, unary_expression p_unary_expression) : base ((uint) ProductionID._addressof_expression_ID, (uint) production_kind.g_addressof_expression_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_and_op = p_token;
			children[1] = m_unary_expression = p_unary_expression;
		}

		public addressof_expression () { }

		// Copy constructor

		public addressof_expression (addressof_expression p_addressof_expression) : base (p_addressof_expression.id, p_addressof_expression.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_addressof_expression.appInfo;
			switch ((production_kind) p_addressof_expression.kind)
			{
				case production_kind.g_addressof_expression_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_and_op = (p_addressof_expression.m_and_op != null) ? new SyntaxTreeToken (p_addressof_expression.m_and_op) : null) != null) m_and_op.parent = this;
					if ((children [1] = m_unary_expression = (p_addressof_expression.m_unary_expression != null) ? new unary_expression (p_addressof_expression.m_unary_expression) : null) != null) m_unary_expression.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "addressof_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new addressof_expression (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_and_op?.Dispose ();
			m_unary_expression?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule addressof-expression

		// Content changing function(s) associated with production(s) of syntax rule addressof-expression

		//
		// Content changing function associated with following production(s)
		// addressof-expression -> '&' unary-expression

		//

		public void change(SyntaxTreeToken p_token, unary_expression p_unary_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_addressof_expression_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_and_op = p_token;
			children [1] = m_unary_expression = p_unary_expression;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule addressof-expression
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_and_op != null) && m_and_op.checkInclusion (element) ||
				(m_unary_expression != null) && m_unary_expression.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule addressof-expression

		//
		// emit production tree node associated with any production of syntax rule addressof-expression
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_addressof_expression_1:
					// emit syntax tree node associated with production
					// addressof-expression: '&' unary-expression

					s += m_and_op.Emit (depth - 1);
					s += " ";
					s += m_unary_expression.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule addressof-expression
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "addressof_expression (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_addressof_expression_1:
					// emit syntax tree node associated with production
					// addressof-expression: '&' unary-expression

					s += "and_op";
					s += ' ';
					s += m_unary_expression.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule addressof-expression

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule addressof-expression with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			addressof_expression.production_kind kind = (addressof_expression.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case addressof_expression.production_kind.g_addressof_expression_1:
					// traverse syntax tree node associated with production
					// addressof-expression: '&' unary-expression

						m_and_op.Visit (visitor, appData);
						m_unary_expression.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_and_op?.reparent (this);
			m_unary_expression?.reparent (this);
		}

		//
		// initialize object associated with syntax rule addressof-expression
		//

		public void _init ()
		{
			m_and_op = null;
			m_unary_expression = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule addressof-expression

		// counter of all nodes associated with syntax rule addressof-expression
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule addressof-expression
		[DataMember (Name = "m_and_op")] public SyntaxTreeToken m_and_op { get; private set; }
		[DataMember (Name = "m_unary_expression")] public unary_expression m_unary_expression { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule addressof-expression

		// delegate function (callback) prototype associated with syntax rule addressof-expression
		public delegate bool addressof_expression_Callback (SyntaxTreeCallbackReason reason, addressof_expression.production_kind kind, addressof_expression p_addressof_expression);

		// event associated with syntax rule addressof-expression
		public event addressof_expression_Callback addressof_expression_Event;

		// event trigger associated with syntax rule addressof-expression
		public bool Raise_addressof_expression_Event (SyntaxTreeCallbackReason reason, addressof_expression.production_kind kind, addressof_expression p_addressof_expression)
		{
			bool? status = addressof_expression_Event?.Invoke (reason, kind, p_addressof_expression);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule addressof-expression
		//
		// traverse syntax tree node associated with any production of syntax rule addressof-expression
		//

		public void Traverse (addressof_expression p_addressof_expression)
		{
			if (p_addressof_expression.isLocked())
				return;
			p_addressof_expression.dolock();
			addressof_expression.production_kind kind = (addressof_expression.production_kind) p_addressof_expression.kind;
			p_addressof_expression.turn_reset ();
			if (Raise_addressof_expression_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_addressof_expression))
			switch (kind)
			{
				case addressof_expression.production_kind.g_addressof_expression_1:
					// traverse syntax tree node associated with production
					// addressof-expression: '&' unary-expression

					if (Raise_addressof_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_addressof_expression))
						Traverse (p_addressof_expression.m_unary_expression);
					p_addressof_expression.turn_inc ();
					Raise_addressof_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_addressof_expression);
				break;
			}
			Raise_addressof_expression_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_addressof_expression);
			p_addressof_expression.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule addressof-expression
		//

		public void TraverseCommon (addressof_expression p_addressof_expression)
		{
			addressof_expression.production_kind kind = (addressof_expression.production_kind) p_addressof_expression.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_addressof_expression))
			switch (kind)
			{
				case addressof_expression.production_kind.g_addressof_expression_1:
					// traverse syntax tree node associated with production
					// addressof-expression: '&' unary-expression

						TraverseCommon (p_addressof_expression.m_and_op);
						TraverseCommon (p_addressof_expression.m_unary_expression);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_addressof_expression);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule addressof-expression

		//
		// create syntax tree node associated with production
		// addressof-expression: '&' unary-expression

		//

		public addressof_expression addressof_expression_1 (SyntaxTreeToken p_token, unary_expression p_unary_expression)
		{
			addressof_expression p_addressof_expression_ref = new addressof_expression(p_token, p_unary_expression);
			p_token.parent = p_addressof_expression_ref;
			p_unary_expression.parent = p_addressof_expression_ref;
			Raise_addressof_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, addressof_expression.production_kind.g_addressof_expression_1, p_addressof_expression_ref);
			return p_addressof_expression_ref;
		}
		#endregion
	};
}
