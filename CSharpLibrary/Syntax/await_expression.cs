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
	// class associated with syntax rule await-expression
	//

	[DataContract]
	public class	await_expression : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule await-expression
		public enum production_kind : ushort	// enumerated production(s) of syntax rule await-expression
		{
			g_await_expression_1 = 1,	// await unary-expression

		};
		#endregion
		#region production markers associated with the syntax rule await-expression

		// markers associated with production: await-expression -> await unary-expression

		public enum production_marker_1 : ushort
		{
			m_unary_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule await-expression

		// Constructor declaration(s) associated with production(s) of syntax rule await-expression

		//
		// Constructor associated with the following production(s)
		// await-expression -> await unary-expression

		//

		public await_expression (SyntaxTreeToken p_token, unary_expression p_unary_expression) : base ((uint) ProductionID._await_expression_ID, (uint) production_kind.g_await_expression_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_await = p_token;
			children[1] = m_unary_expression = p_unary_expression;
		}

		public await_expression () { }

		// Copy constructor

		public await_expression (await_expression p_await_expression) : base (p_await_expression.id, p_await_expression.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_await_expression.appInfo;
			switch ((production_kind) p_await_expression.kind)
			{
				case production_kind.g_await_expression_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_await = (p_await_expression.m_await != null) ? new SyntaxTreeToken (p_await_expression.m_await) : null) != null) m_await.parent = this;
					if ((children [1] = m_unary_expression = (p_await_expression.m_unary_expression != null) ? new unary_expression (p_await_expression.m_unary_expression) : null) != null) m_unary_expression.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "await_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new await_expression (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_await?.Dispose ();
			m_unary_expression?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule await-expression

		// Content changing function(s) associated with production(s) of syntax rule await-expression

		//
		// Content changing function associated with following production(s)
		// await-expression -> await unary-expression

		//

		public void change(SyntaxTreeToken p_token, unary_expression p_unary_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_await_expression_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_await = p_token;
			children [1] = m_unary_expression = p_unary_expression;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule await-expression
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_await != null) && m_await.checkInclusion (element) ||
				(m_unary_expression != null) && m_unary_expression.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule await-expression

		//
		// emit production tree node associated with any production of syntax rule await-expression
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_await_expression_1:
					// emit syntax tree node associated with production
					// await-expression: await unary-expression

					s += m_await.Emit (depth - 1);
					s += " ";
					s += m_unary_expression.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule await-expression
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "await_expression (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_await_expression_1:
					// emit syntax tree node associated with production
					// await-expression: await unary-expression

					s += "await";
					s += ' ';
					s += m_unary_expression.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule await-expression

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule await-expression with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			await_expression.production_kind kind = (await_expression.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case await_expression.production_kind.g_await_expression_1:
					// traverse syntax tree node associated with production
					// await-expression: await unary-expression

						m_await.Visit (visitor, appData);
						m_unary_expression.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_await?.reparent (this);
			m_unary_expression?.reparent (this);
		}

		//
		// initialize object associated with syntax rule await-expression
		//

		public void _init ()
		{
			m_await = null;
			m_unary_expression = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule await-expression

		// counter of all nodes associated with syntax rule await-expression
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule await-expression
		[DataMember (Name = "m_await")] public SyntaxTreeToken m_await { get; private set; }
		[DataMember (Name = "m_unary_expression")] public unary_expression m_unary_expression { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule await-expression

		// delegate function (callback) prototype associated with syntax rule await-expression
		public delegate bool await_expression_Callback (SyntaxTreeCallbackReason reason, await_expression.production_kind kind, await_expression p_await_expression);

		// event associated with syntax rule await-expression
		public event await_expression_Callback await_expression_Event;

		// event trigger associated with syntax rule await-expression
		public bool Raise_await_expression_Event (SyntaxTreeCallbackReason reason, await_expression.production_kind kind, await_expression p_await_expression)
		{
			bool? status = await_expression_Event?.Invoke (reason, kind, p_await_expression);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule await-expression
		//
		// traverse syntax tree node associated with any production of syntax rule await-expression
		//

		public void Traverse (await_expression p_await_expression)
		{
			if (p_await_expression.isLocked())
				return;
			p_await_expression.dolock();
			await_expression.production_kind kind = (await_expression.production_kind) p_await_expression.kind;
			p_await_expression.turn_reset ();
			if (Raise_await_expression_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_await_expression))
			switch (kind)
			{
				case await_expression.production_kind.g_await_expression_1:
					// traverse syntax tree node associated with production
					// await-expression: await unary-expression

					if (Raise_await_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_await_expression))
						Traverse (p_await_expression.m_unary_expression);
					p_await_expression.turn_inc ();
					Raise_await_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_await_expression);
				break;
			}
			Raise_await_expression_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_await_expression);
			p_await_expression.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule await-expression
		//

		public void TraverseCommon (await_expression p_await_expression)
		{
			await_expression.production_kind kind = (await_expression.production_kind) p_await_expression.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_await_expression))
			switch (kind)
			{
				case await_expression.production_kind.g_await_expression_1:
					// traverse syntax tree node associated with production
					// await-expression: await unary-expression

						TraverseCommon (p_await_expression.m_await);
						TraverseCommon (p_await_expression.m_unary_expression);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_await_expression);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule await-expression

		//
		// create syntax tree node associated with production
		// await-expression: await unary-expression

		//

		public await_expression await_expression_1 (SyntaxTreeToken p_token, unary_expression p_unary_expression)
		{
			await_expression p_await_expression_ref = new await_expression(p_token, p_unary_expression);
			p_token.parent = p_await_expression_ref;
			p_unary_expression.parent = p_await_expression_ref;
			Raise_await_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, await_expression.production_kind.g_await_expression_1, p_await_expression_ref);
			return p_await_expression_ref;
		}
		#endregion
	};
}
