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
	// class associated with syntax rule unmanaged-type
	//

	[DataContract]
	public class	unmanaged_type : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule unmanaged-type
		public enum production_kind : ushort	// enumerated production(s) of syntax rule unmanaged-type
		{
			g_unmanaged_type_1 = 1,	// value-type

		};
		#endregion
		#region production markers associated with the syntax rule unmanaged-type

		// markers associated with production: unmanaged-type -> value-type

		public enum production_marker_1 : ushort
		{
			m_value_type,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule unmanaged-type

		// Constructor declaration(s) associated with production(s) of syntax rule unmanaged-type

		//
		// Constructor associated with the following production(s)
		// unmanaged-type -> value-type

		//

		public unmanaged_type (value_type p_value_type) : base ((uint) ProductionID._unmanaged_type_ID, (uint) production_kind.g_unmanaged_type_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_value_type = p_value_type;
		}

		public unmanaged_type () { }

		// Copy constructor

		public unmanaged_type (unmanaged_type p_unmanaged_type) : base (p_unmanaged_type.id, p_unmanaged_type.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_unmanaged_type.appInfo;
			switch ((production_kind) p_unmanaged_type.kind)
			{
				case production_kind.g_unmanaged_type_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_value_type = (p_unmanaged_type.m_value_type != null) ? new value_type (p_unmanaged_type.m_value_type) : null) != null) m_value_type.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "unmanaged_type" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new unmanaged_type (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_value_type?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule unmanaged-type

		// Content changing function(s) associated with production(s) of syntax rule unmanaged-type

		//
		// Content changing function associated with following production(s)
		// unmanaged-type -> value-type

		//

		public void change(value_type p_value_type)
		{
			_init ();
			this.kind = (uint) production_kind.g_unmanaged_type_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_value_type = p_value_type;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule unmanaged-type
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_value_type != null) && m_value_type.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule unmanaged-type

		//
		// emit production tree node associated with any production of syntax rule unmanaged-type
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_unmanaged_type_1:
					// emit syntax tree node associated with production
					// unmanaged-type: value-type

					s += m_value_type.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule unmanaged-type
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "unmanaged_type (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_unmanaged_type_1:
					// emit syntax tree node associated with production
					// unmanaged-type: value-type

					s += m_value_type.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule unmanaged-type

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule unmanaged-type with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			unmanaged_type.production_kind kind = (unmanaged_type.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case unmanaged_type.production_kind.g_unmanaged_type_1:
					// traverse syntax tree node associated with production
					// unmanaged-type: value-type

						m_value_type.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_value_type?.reparent (this);
		}

		//
		// initialize object associated with syntax rule unmanaged-type
		//

		public void _init ()
		{
			m_value_type = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule unmanaged-type

		// counter of all nodes associated with syntax rule unmanaged-type
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule unmanaged-type
		[DataMember (Name = "m_value_type")] public value_type m_value_type { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule unmanaged-type

		// delegate function (callback) prototype associated with syntax rule unmanaged-type
		public delegate bool unmanaged_type_Callback (SyntaxTreeCallbackReason reason, unmanaged_type.production_kind kind, unmanaged_type p_unmanaged_type);

		// event associated with syntax rule unmanaged-type
		public event unmanaged_type_Callback unmanaged_type_Event;

		// event trigger associated with syntax rule unmanaged-type
		public bool Raise_unmanaged_type_Event (SyntaxTreeCallbackReason reason, unmanaged_type.production_kind kind, unmanaged_type p_unmanaged_type)
		{
			bool? status = unmanaged_type_Event?.Invoke (reason, kind, p_unmanaged_type);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule unmanaged-type
		//
		// traverse syntax tree node associated with any production of syntax rule unmanaged-type
		//

		public void Traverse (unmanaged_type p_unmanaged_type)
		{
			if (p_unmanaged_type.isLocked())
				return;
			p_unmanaged_type.dolock();
			unmanaged_type.production_kind kind = (unmanaged_type.production_kind) p_unmanaged_type.kind;
			p_unmanaged_type.turn_reset ();
			if (Raise_unmanaged_type_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_unmanaged_type))
			switch (kind)
			{
				case unmanaged_type.production_kind.g_unmanaged_type_1:
					// traverse syntax tree node associated with production
					// unmanaged-type: value-type

					if (Raise_unmanaged_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unmanaged_type))
						Traverse (p_unmanaged_type.m_value_type);
					p_unmanaged_type.turn_inc ();
					Raise_unmanaged_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unmanaged_type);
				break;
			}
			Raise_unmanaged_type_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_unmanaged_type);
			p_unmanaged_type.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule unmanaged-type
		//

		public void TraverseCommon (unmanaged_type p_unmanaged_type)
		{
			unmanaged_type.production_kind kind = (unmanaged_type.production_kind) p_unmanaged_type.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_unmanaged_type))
			switch (kind)
			{
				case unmanaged_type.production_kind.g_unmanaged_type_1:
					// traverse syntax tree node associated with production
					// unmanaged-type: value-type

						TraverseCommon (p_unmanaged_type.m_value_type);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_unmanaged_type);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule unmanaged-type

		//
		// create syntax tree node associated with production
		// unmanaged-type: value-type

		//

		public unmanaged_type unmanaged_type_1 (value_type p_value_type)
		{
			unmanaged_type p_unmanaged_type_ref = new unmanaged_type(p_value_type);
			p_value_type.parent = p_unmanaged_type_ref;
			Raise_unmanaged_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, unmanaged_type.production_kind.g_unmanaged_type_1, p_unmanaged_type_ref);
			return p_unmanaged_type_ref;
		}
		#endregion
	};
}
