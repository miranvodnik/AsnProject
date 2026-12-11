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
	// class associated with syntax rule local-function-declaration
	//

	[DataContract]
	public class	local_function_declaration : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule local-function-declaration
		public enum production_kind : ushort	// enumerated production(s) of syntax rule local-function-declaration
		{
			g_local_function_declaration_1 = 1,	// local-function-header local-function-body

		};
		#endregion
		#region production markers associated with the syntax rule local-function-declaration

		// markers associated with production: local-function-declaration -> local-function-header local-function-body

		public enum production_marker_1 : ushort
		{
			m_local_function_header,
			m_local_function_body,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule local-function-declaration

		// Constructor declaration(s) associated with production(s) of syntax rule local-function-declaration

		//
		// Constructor associated with the following production(s)
		// local-function-declaration -> local-function-header local-function-body

		//

		public local_function_declaration (local_function_header p_local_function_header, local_function_body p_local_function_body) : base ((uint) ProductionID._local_function_declaration_ID, (uint) production_kind.g_local_function_declaration_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_local_function_header = p_local_function_header;
			children[1] = m_local_function_body = p_local_function_body;
		}

		public local_function_declaration () { }

		// Copy constructor

		public local_function_declaration (local_function_declaration p_local_function_declaration) : base (p_local_function_declaration.id, p_local_function_declaration.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_local_function_declaration.appInfo;
			switch ((production_kind) p_local_function_declaration.kind)
			{
				case production_kind.g_local_function_declaration_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_local_function_header = (p_local_function_declaration.m_local_function_header != null) ? new local_function_header (p_local_function_declaration.m_local_function_header) : null) != null) m_local_function_header.parent = this;
					if ((children [1] = m_local_function_body = (p_local_function_declaration.m_local_function_body != null) ? new local_function_body (p_local_function_declaration.m_local_function_body) : null) != null) m_local_function_body.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "local_function_declaration" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new local_function_declaration (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_local_function_header?.Dispose ();
			m_local_function_body?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule local-function-declaration

		// Content changing function(s) associated with production(s) of syntax rule local-function-declaration

		//
		// Content changing function associated with following production(s)
		// local-function-declaration -> local-function-header local-function-body

		//

		public void change(local_function_header p_local_function_header, local_function_body p_local_function_body)
		{
			_init ();
			this.kind = (uint) production_kind.g_local_function_declaration_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_local_function_header = p_local_function_header;
			children [1] = m_local_function_body = p_local_function_body;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule local-function-declaration
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_local_function_header != null) && m_local_function_header.checkInclusion (element) ||
				(m_local_function_body != null) && m_local_function_body.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule local-function-declaration

		//
		// emit production tree node associated with any production of syntax rule local-function-declaration
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_local_function_declaration_1:
					// emit syntax tree node associated with production
					// local-function-declaration: local-function-header local-function-body

					s += m_local_function_header.Emit (depth - 1);
					s += " ";
					s += m_local_function_body.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule local-function-declaration
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "local_function_declaration (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_local_function_declaration_1:
					// emit syntax tree node associated with production
					// local-function-declaration: local-function-header local-function-body

					s += m_local_function_header.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_local_function_body.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule local-function-declaration

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule local-function-declaration with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			local_function_declaration.production_kind kind = (local_function_declaration.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case local_function_declaration.production_kind.g_local_function_declaration_1:
					// traverse syntax tree node associated with production
					// local-function-declaration: local-function-header local-function-body

						m_local_function_header.Visit (visitor, appData);
						m_local_function_body.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_local_function_header?.reparent (this);
			m_local_function_body?.reparent (this);
		}

		//
		// initialize object associated with syntax rule local-function-declaration
		//

		public void _init ()
		{
			m_local_function_header = null;
			m_local_function_body = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule local-function-declaration

		// counter of all nodes associated with syntax rule local-function-declaration
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule local-function-declaration
		[DataMember (Name = "m_local_function_header")] public local_function_header m_local_function_header { get; private set; }
		[DataMember (Name = "m_local_function_body")] public local_function_body m_local_function_body { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule local-function-declaration

		// delegate function (callback) prototype associated with syntax rule local-function-declaration
		public delegate bool local_function_declaration_Callback (SyntaxTreeCallbackReason reason, local_function_declaration.production_kind kind, local_function_declaration p_local_function_declaration);

		// event associated with syntax rule local-function-declaration
		public event local_function_declaration_Callback local_function_declaration_Event;

		// event trigger associated with syntax rule local-function-declaration
		public bool Raise_local_function_declaration_Event (SyntaxTreeCallbackReason reason, local_function_declaration.production_kind kind, local_function_declaration p_local_function_declaration)
		{
			bool? status = local_function_declaration_Event?.Invoke (reason, kind, p_local_function_declaration);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule local-function-declaration
		//
		// traverse syntax tree node associated with any production of syntax rule local-function-declaration
		//

		public void Traverse (local_function_declaration p_local_function_declaration)
		{
			if (p_local_function_declaration.isLocked())
				return;
			p_local_function_declaration.dolock();
			local_function_declaration.production_kind kind = (local_function_declaration.production_kind) p_local_function_declaration.kind;
			p_local_function_declaration.turn_reset ();
			if (Raise_local_function_declaration_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_local_function_declaration))
			switch (kind)
			{
				case local_function_declaration.production_kind.g_local_function_declaration_1:
					// traverse syntax tree node associated with production
					// local-function-declaration: local-function-header local-function-body

					if (Raise_local_function_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_local_function_declaration))
						Traverse (p_local_function_declaration.m_local_function_header);
					p_local_function_declaration.turn_inc ();
					if (Raise_local_function_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_local_function_declaration))
						Traverse (p_local_function_declaration.m_local_function_body);
					p_local_function_declaration.turn_inc ();
					Raise_local_function_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_local_function_declaration);
				break;
			}
			Raise_local_function_declaration_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_local_function_declaration);
			p_local_function_declaration.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule local-function-declaration
		//

		public void TraverseCommon (local_function_declaration p_local_function_declaration)
		{
			local_function_declaration.production_kind kind = (local_function_declaration.production_kind) p_local_function_declaration.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_local_function_declaration))
			switch (kind)
			{
				case local_function_declaration.production_kind.g_local_function_declaration_1:
					// traverse syntax tree node associated with production
					// local-function-declaration: local-function-header local-function-body

						TraverseCommon (p_local_function_declaration.m_local_function_header);
						TraverseCommon (p_local_function_declaration.m_local_function_body);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_local_function_declaration);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule local-function-declaration

		//
		// create syntax tree node associated with production
		// local-function-declaration: local-function-header local-function-body

		//

		public local_function_declaration local_function_declaration_1 (local_function_header p_local_function_header, local_function_body p_local_function_body)
		{
			local_function_declaration p_local_function_declaration_ref = new local_function_declaration(p_local_function_header, p_local_function_body);
			p_local_function_header.parent = p_local_function_declaration_ref;
			p_local_function_body.parent = p_local_function_declaration_ref;
			Raise_local_function_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, local_function_declaration.production_kind.g_local_function_declaration_1, p_local_function_declaration_ref);
			return p_local_function_declaration_ref;
		}
		#endregion
	};
}
