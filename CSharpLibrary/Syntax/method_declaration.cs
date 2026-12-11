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
	// class associated with syntax rule method-declaration
	//

	[DataContract]
	public class	method_declaration : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule method-declaration
		public enum production_kind : ushort	// enumerated production(s) of syntax rule method-declaration
		{
			g_method_declaration_1 = 1,	// method-header method-body

		};
		#endregion
		#region production markers associated with the syntax rule method-declaration

		// markers associated with production: method-declaration -> method-header method-body

		public enum production_marker_1 : ushort
		{
			m_method_header,
			m_method_body,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule method-declaration

		// Constructor declaration(s) associated with production(s) of syntax rule method-declaration

		//
		// Constructor associated with the following production(s)
		// method-declaration -> method-header method-body

		//

		public method_declaration (method_header p_method_header, method_body p_method_body) : base ((uint) ProductionID._method_declaration_ID, (uint) production_kind.g_method_declaration_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_method_header = p_method_header;
			children[1] = m_method_body = p_method_body;
		}

		public method_declaration () { }

		// Copy constructor

		public method_declaration (method_declaration p_method_declaration) : base (p_method_declaration.id, p_method_declaration.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_method_declaration.appInfo;
			switch ((production_kind) p_method_declaration.kind)
			{
				case production_kind.g_method_declaration_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_method_header = (p_method_declaration.m_method_header != null) ? new method_header (p_method_declaration.m_method_header) : null) != null) m_method_header.parent = this;
					if ((children [1] = m_method_body = (p_method_declaration.m_method_body != null) ? new method_body (p_method_declaration.m_method_body) : null) != null) m_method_body.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "method_declaration" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new method_declaration (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_method_header?.Dispose ();
			m_method_body?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule method-declaration

		// Content changing function(s) associated with production(s) of syntax rule method-declaration

		//
		// Content changing function associated with following production(s)
		// method-declaration -> method-header method-body

		//

		public void change(method_header p_method_header, method_body p_method_body)
		{
			_init ();
			this.kind = (uint) production_kind.g_method_declaration_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_method_header = p_method_header;
			children [1] = m_method_body = p_method_body;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule method-declaration
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_method_header != null) && m_method_header.checkInclusion (element) ||
				(m_method_body != null) && m_method_body.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule method-declaration

		//
		// emit production tree node associated with any production of syntax rule method-declaration
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_method_declaration_1:
					// emit syntax tree node associated with production
					// method-declaration: method-header method-body

					s += m_method_header.Emit (depth - 1);
					s += " ";
					s += m_method_body.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule method-declaration
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "method_declaration (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_method_declaration_1:
					// emit syntax tree node associated with production
					// method-declaration: method-header method-body

					s += m_method_header.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_method_body.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule method-declaration

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule method-declaration with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			method_declaration.production_kind kind = (method_declaration.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case method_declaration.production_kind.g_method_declaration_1:
					// traverse syntax tree node associated with production
					// method-declaration: method-header method-body

						m_method_header.Visit (visitor, appData);
						m_method_body.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_method_header?.reparent (this);
			m_method_body?.reparent (this);
		}

		//
		// initialize object associated with syntax rule method-declaration
		//

		public void _init ()
		{
			m_method_header = null;
			m_method_body = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule method-declaration

		// counter of all nodes associated with syntax rule method-declaration
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule method-declaration
		[DataMember (Name = "m_method_header")] public method_header m_method_header { get; private set; }
		[DataMember (Name = "m_method_body")] public method_body m_method_body { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule method-declaration

		// delegate function (callback) prototype associated with syntax rule method-declaration
		public delegate bool method_declaration_Callback (SyntaxTreeCallbackReason reason, method_declaration.production_kind kind, method_declaration p_method_declaration);

		// event associated with syntax rule method-declaration
		public event method_declaration_Callback method_declaration_Event;

		// event trigger associated with syntax rule method-declaration
		public bool Raise_method_declaration_Event (SyntaxTreeCallbackReason reason, method_declaration.production_kind kind, method_declaration p_method_declaration)
		{
			bool? status = method_declaration_Event?.Invoke (reason, kind, p_method_declaration);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule method-declaration
		//
		// traverse syntax tree node associated with any production of syntax rule method-declaration
		//

		public void Traverse (method_declaration p_method_declaration)
		{
			if (p_method_declaration.isLocked())
				return;
			p_method_declaration.dolock();
			method_declaration.production_kind kind = (method_declaration.production_kind) p_method_declaration.kind;
			p_method_declaration.turn_reset ();
			if (Raise_method_declaration_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_method_declaration))
			switch (kind)
			{
				case method_declaration.production_kind.g_method_declaration_1:
					// traverse syntax tree node associated with production
					// method-declaration: method-header method-body

					if (Raise_method_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_method_declaration))
						Traverse (p_method_declaration.m_method_header);
					p_method_declaration.turn_inc ();
					if (Raise_method_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_method_declaration))
						Traverse (p_method_declaration.m_method_body);
					p_method_declaration.turn_inc ();
					Raise_method_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_method_declaration);
				break;
			}
			Raise_method_declaration_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_method_declaration);
			p_method_declaration.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule method-declaration
		//

		public void TraverseCommon (method_declaration p_method_declaration)
		{
			method_declaration.production_kind kind = (method_declaration.production_kind) p_method_declaration.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_method_declaration))
			switch (kind)
			{
				case method_declaration.production_kind.g_method_declaration_1:
					// traverse syntax tree node associated with production
					// method-declaration: method-header method-body

						TraverseCommon (p_method_declaration.m_method_header);
						TraverseCommon (p_method_declaration.m_method_body);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_method_declaration);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule method-declaration

		//
		// create syntax tree node associated with production
		// method-declaration: method-header method-body

		//

		public method_declaration method_declaration_1 (method_header p_method_header, method_body p_method_body)
		{
			method_declaration p_method_declaration_ref = new method_declaration(p_method_header, p_method_body);
			p_method_header.parent = p_method_declaration_ref;
			p_method_body.parent = p_method_declaration_ref;
			Raise_method_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, method_declaration.production_kind.g_method_declaration_1, p_method_declaration_ref);
			return p_method_declaration_ref;
		}
		#endregion
	};
}
