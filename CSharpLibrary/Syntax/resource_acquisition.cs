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
	// class associated with syntax rule resource-acquisition
	//

	[DataContract]
	public class	resource_acquisition : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule resource-acquisition
		public enum production_kind : ushort	// enumerated production(s) of syntax rule resource-acquisition
		{
			g_resource_acquisition_1 = 1,	// local-variable-declaration

			g_resource_acquisition_2 = 2,	// expression

		};
		#endregion
		#region production markers associated with the syntax rule resource-acquisition

		// markers associated with production: resource-acquisition -> local-variable-declaration

		public enum production_marker_1 : ushort
		{
			m_local_variable_declaration,
			final
		};

		// markers associated with production: resource-acquisition -> expression

		public enum production_marker_2 : ushort
		{
			m_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule resource-acquisition

		// Constructor declaration(s) associated with production(s) of syntax rule resource-acquisition

		//
		// Constructor associated with the following production(s)
		// resource-acquisition -> local-variable-declaration

		//

		public resource_acquisition (local_variable_declaration p_local_variable_declaration) : base ((uint) ProductionID._resource_acquisition_ID, (uint) production_kind.g_resource_acquisition_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_local_variable_declaration = p_local_variable_declaration;
		}

		//
		// Constructor associated with the following production(s)
		// resource-acquisition -> expression

		//

		public resource_acquisition (expression p_expression) : base ((uint) ProductionID._resource_acquisition_ID, (uint) production_kind.g_resource_acquisition_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_expression = p_expression;
		}

		public resource_acquisition () { }

		// Copy constructor

		public resource_acquisition (resource_acquisition p_resource_acquisition) : base (p_resource_acquisition.id, p_resource_acquisition.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_resource_acquisition.appInfo;
			switch ((production_kind) p_resource_acquisition.kind)
			{
				case production_kind.g_resource_acquisition_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_local_variable_declaration = (p_resource_acquisition.m_local_variable_declaration != null) ? new local_variable_declaration (p_resource_acquisition.m_local_variable_declaration) : null) != null) m_local_variable_declaration.parent = this;
					break;
				case production_kind.g_resource_acquisition_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_expression = (p_resource_acquisition.m_expression != null) ? new expression (p_resource_acquisition.m_expression) : null) != null) m_expression.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "resource_acquisition" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new resource_acquisition (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_local_variable_declaration?.Dispose ();
			m_expression?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule resource-acquisition

		// Content changing function(s) associated with production(s) of syntax rule resource-acquisition

		//
		// Content changing function associated with following production(s)
		// resource-acquisition -> local-variable-declaration

		//

		public void change(local_variable_declaration p_local_variable_declaration)
		{
			_init ();
			this.kind = (uint) production_kind.g_resource_acquisition_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_local_variable_declaration = p_local_variable_declaration;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// resource-acquisition -> expression

		//

		public void change(expression p_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_resource_acquisition_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_expression = p_expression;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule resource-acquisition
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_local_variable_declaration != null) && m_local_variable_declaration.checkInclusion (element) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule resource-acquisition

		//
		// emit production tree node associated with any production of syntax rule resource-acquisition
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_resource_acquisition_1:
					// emit syntax tree node associated with production
					// resource-acquisition: local-variable-declaration

					s += m_local_variable_declaration.Emit (depth - 1);
				break;
				case production_kind.g_resource_acquisition_2:
					// emit syntax tree node associated with production
					// resource-acquisition: expression

					s += m_expression.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule resource-acquisition
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "resource_acquisition (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_resource_acquisition_1:
					// emit syntax tree node associated with production
					// resource-acquisition: local-variable-declaration

					s += m_local_variable_declaration.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_resource_acquisition_2:
					// emit syntax tree node associated with production
					// resource-acquisition: expression

					s += m_expression.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule resource-acquisition

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule resource-acquisition with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			resource_acquisition.production_kind kind = (resource_acquisition.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case resource_acquisition.production_kind.g_resource_acquisition_1:
					// traverse syntax tree node associated with production
					// resource-acquisition: local-variable-declaration

						m_local_variable_declaration.Visit (visitor, appData);
				break;
				case resource_acquisition.production_kind.g_resource_acquisition_2:
					// traverse syntax tree node associated with production
					// resource-acquisition: expression

						m_expression.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_local_variable_declaration?.reparent (this);
			m_expression?.reparent (this);
		}

		//
		// initialize object associated with syntax rule resource-acquisition
		//

		public void _init ()
		{
			m_local_variable_declaration = null;
			m_expression = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule resource-acquisition

		// counter of all nodes associated with syntax rule resource-acquisition
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule resource-acquisition
		[DataMember (Name = "m_local_variable_declaration")] public local_variable_declaration m_local_variable_declaration { get; private set; }
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule resource-acquisition

		// delegate function (callback) prototype associated with syntax rule resource-acquisition
		public delegate bool resource_acquisition_Callback (SyntaxTreeCallbackReason reason, resource_acquisition.production_kind kind, resource_acquisition p_resource_acquisition);

		// event associated with syntax rule resource-acquisition
		public event resource_acquisition_Callback resource_acquisition_Event;

		// event trigger associated with syntax rule resource-acquisition
		public bool Raise_resource_acquisition_Event (SyntaxTreeCallbackReason reason, resource_acquisition.production_kind kind, resource_acquisition p_resource_acquisition)
		{
			bool? status = resource_acquisition_Event?.Invoke (reason, kind, p_resource_acquisition);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule resource-acquisition
		//
		// traverse syntax tree node associated with any production of syntax rule resource-acquisition
		//

		public void Traverse (resource_acquisition p_resource_acquisition)
		{
			if (p_resource_acquisition.isLocked())
				return;
			p_resource_acquisition.dolock();
			resource_acquisition.production_kind kind = (resource_acquisition.production_kind) p_resource_acquisition.kind;
			p_resource_acquisition.turn_reset ();
			if (Raise_resource_acquisition_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_resource_acquisition))
			switch (kind)
			{
				case resource_acquisition.production_kind.g_resource_acquisition_1:
					// traverse syntax tree node associated with production
					// resource-acquisition: local-variable-declaration

					if (Raise_resource_acquisition_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_resource_acquisition))
						Traverse (p_resource_acquisition.m_local_variable_declaration);
					p_resource_acquisition.turn_inc ();
					Raise_resource_acquisition_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_resource_acquisition);
				break;
				case resource_acquisition.production_kind.g_resource_acquisition_2:
					// traverse syntax tree node associated with production
					// resource-acquisition: expression

					if (Raise_resource_acquisition_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_resource_acquisition))
						Traverse (p_resource_acquisition.m_expression);
					p_resource_acquisition.turn_inc ();
					Raise_resource_acquisition_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_resource_acquisition);
				break;
			}
			Raise_resource_acquisition_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_resource_acquisition);
			p_resource_acquisition.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule resource-acquisition
		//

		public void TraverseCommon (resource_acquisition p_resource_acquisition)
		{
			resource_acquisition.production_kind kind = (resource_acquisition.production_kind) p_resource_acquisition.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_resource_acquisition))
			switch (kind)
			{
				case resource_acquisition.production_kind.g_resource_acquisition_1:
					// traverse syntax tree node associated with production
					// resource-acquisition: local-variable-declaration

						TraverseCommon (p_resource_acquisition.m_local_variable_declaration);
				break;
				case resource_acquisition.production_kind.g_resource_acquisition_2:
					// traverse syntax tree node associated with production
					// resource-acquisition: expression

						TraverseCommon (p_resource_acquisition.m_expression);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_resource_acquisition);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule resource-acquisition

		//
		// create syntax tree node associated with production
		// resource-acquisition: local-variable-declaration

		//

		public resource_acquisition resource_acquisition_1 (local_variable_declaration p_local_variable_declaration)
		{
			resource_acquisition p_resource_acquisition_ref = new resource_acquisition(p_local_variable_declaration);
			p_local_variable_declaration.parent = p_resource_acquisition_ref;
			Raise_resource_acquisition_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, resource_acquisition.production_kind.g_resource_acquisition_1, p_resource_acquisition_ref);
			return p_resource_acquisition_ref;
		}

		//
		// create syntax tree node associated with production
		// resource-acquisition: expression

		//

		public resource_acquisition resource_acquisition_2 (expression p_expression)
		{
			resource_acquisition p_resource_acquisition_ref = new resource_acquisition(p_expression);
			p_expression.parent = p_resource_acquisition_ref;
			Raise_resource_acquisition_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, resource_acquisition.production_kind.g_resource_acquisition_2, p_resource_acquisition_ref);
			return p_resource_acquisition_ref;
		}
		#endregion
	};
}
