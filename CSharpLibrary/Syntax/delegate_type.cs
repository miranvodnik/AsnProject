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
	// class associated with syntax rule delegate-type
	//

	[DataContract]
	public class	delegate_type : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule delegate-type
		public enum production_kind : ushort	// enumerated production(s) of syntax rule delegate-type
		{
			g_delegate_type_1 = 1,	// type-name

		};
		#endregion
		#region production markers associated with the syntax rule delegate-type

		// markers associated with production: delegate-type -> type-name

		public enum production_marker_1 : ushort
		{
			m_type_name,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule delegate-type

		// Constructor declaration(s) associated with production(s) of syntax rule delegate-type

		//
		// Constructor associated with the following production(s)
		// delegate-type -> type-name

		//

		public delegate_type (type_name p_type_name) : base ((uint) ProductionID._delegate_type_ID, (uint) production_kind.g_delegate_type_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_type_name = p_type_name;
		}

		public delegate_type () { }

		// Copy constructor

		public delegate_type (delegate_type p_delegate_type) : base (p_delegate_type.id, p_delegate_type.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_delegate_type.appInfo;
			switch ((production_kind) p_delegate_type.kind)
			{
				case production_kind.g_delegate_type_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_type_name = (p_delegate_type.m_type_name != null) ? new type_name (p_delegate_type.m_type_name) : null) != null) m_type_name.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "delegate_type" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new delegate_type (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_type_name?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule delegate-type

		// Content changing function(s) associated with production(s) of syntax rule delegate-type

		//
		// Content changing function associated with following production(s)
		// delegate-type -> type-name

		//

		public void change(type_name p_type_name)
		{
			_init ();
			this.kind = (uint) production_kind.g_delegate_type_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_type_name = p_type_name;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule delegate-type
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_type_name != null) && m_type_name.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule delegate-type

		//
		// emit production tree node associated with any production of syntax rule delegate-type
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_delegate_type_1:
					// emit syntax tree node associated with production
					// delegate-type: type-name

					s += m_type_name.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule delegate-type
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "delegate_type (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_delegate_type_1:
					// emit syntax tree node associated with production
					// delegate-type: type-name

					s += m_type_name.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule delegate-type

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule delegate-type with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			delegate_type.production_kind kind = (delegate_type.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case delegate_type.production_kind.g_delegate_type_1:
					// traverse syntax tree node associated with production
					// delegate-type: type-name

						m_type_name.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_type_name?.reparent (this);
		}

		//
		// initialize object associated with syntax rule delegate-type
		//

		public void _init ()
		{
			m_type_name = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule delegate-type

		// counter of all nodes associated with syntax rule delegate-type
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule delegate-type
		[DataMember (Name = "m_type_name")] public type_name m_type_name { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule delegate-type

		// delegate function (callback) prototype associated with syntax rule delegate-type
		public delegate bool delegate_type_Callback (SyntaxTreeCallbackReason reason, delegate_type.production_kind kind, delegate_type p_delegate_type);

		// event associated with syntax rule delegate-type
		public event delegate_type_Callback delegate_type_Event;

		// event trigger associated with syntax rule delegate-type
		public bool Raise_delegate_type_Event (SyntaxTreeCallbackReason reason, delegate_type.production_kind kind, delegate_type p_delegate_type)
		{
			bool? status = delegate_type_Event?.Invoke (reason, kind, p_delegate_type);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule delegate-type
		//
		// traverse syntax tree node associated with any production of syntax rule delegate-type
		//

		public void Traverse (delegate_type p_delegate_type)
		{
			if (p_delegate_type.isLocked())
				return;
			p_delegate_type.dolock();
			delegate_type.production_kind kind = (delegate_type.production_kind) p_delegate_type.kind;
			p_delegate_type.turn_reset ();
			if (Raise_delegate_type_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_delegate_type))
			switch (kind)
			{
				case delegate_type.production_kind.g_delegate_type_1:
					// traverse syntax tree node associated with production
					// delegate-type: type-name

					if (Raise_delegate_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_delegate_type))
						Traverse (p_delegate_type.m_type_name);
					p_delegate_type.turn_inc ();
					Raise_delegate_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_delegate_type);
				break;
			}
			Raise_delegate_type_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_delegate_type);
			p_delegate_type.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule delegate-type
		//

		public void TraverseCommon (delegate_type p_delegate_type)
		{
			delegate_type.production_kind kind = (delegate_type.production_kind) p_delegate_type.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_delegate_type))
			switch (kind)
			{
				case delegate_type.production_kind.g_delegate_type_1:
					// traverse syntax tree node associated with production
					// delegate-type: type-name

						TraverseCommon (p_delegate_type.m_type_name);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_delegate_type);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule delegate-type

		//
		// create syntax tree node associated with production
		// delegate-type: type-name

		//

		public delegate_type delegate_type_1 (type_name p_type_name)
		{
			delegate_type p_delegate_type_ref = new delegate_type(p_type_name);
			p_type_name.parent = p_delegate_type_ref;
			Raise_delegate_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, delegate_type.production_kind.g_delegate_type_1, p_delegate_type_ref);
			return p_delegate_type_ref;
		}
		#endregion
	};
}
